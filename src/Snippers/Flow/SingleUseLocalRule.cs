using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Flow;

/// <summary>A rule that reports a local that is read once, where its value could be written in its place.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SingleUseLocalRule() : RuleEnvelope(
    "SNIP3002_SingleUseLocal",
    "A local that is read once is written where it is read",
    "'{0}' is read once. Write its value where it is read.",
    DiagnosticSeverity.Warning,
    new NodeInspection<LocalDeclarationStatementSyntax>(
        Report,
        SyntaxKind.LocalDeclarationStatement
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, LocalDeclarationStatementSyntax statement, DiagnosticDescriptor descriptor)
    {
        if (!statement.IsConst && statement.UsingKeyword.IsKind(SyntaxKind.None))
            foreach (var local in statement.Declaration.Variables.Where(local => IsReplaceable(context.SemanticModel, context.Options, statement, local)))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        local.GetLocation(),
                        local.Identifier.ValueText
                    )
                );
    }

    private static bool IsReplaceable(SemanticModel model, AnalyzerOptions options, LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        local.Initializer is { Value: { } value } &&
        FitsWithoutConversion(model, value) &&
        !OccursInDisabledCode(statement, local) &&
        Reads(model, statement, local) is { Count: 1 } reads &&
        !NeedsVariable(model, value, reads[0]) &&
        LanguageAllowsValue(value, reads[0]) &&
        (
            model.GetConstantValue(value).HasValue ||
            StaysTheSame(model, options, statement, value, reads[0]) ||
            IsReachedOnce(statement, value, reads[0]) && KeepsEvaluationOrder(model, statement, local, value, reads[0])
        );

    private static bool StaysTheSame(SemanticModel model, AnalyzerOptions options, LocalDeclarationStatementSyntax statement, ExpressionSyntax value, IdentifierNameSyntax read) =>
        new IsPure(value, model, options)
            .Holds() &&
        !read.Ancestors()
            .TakeWhile(node => node != statement.Parent)
            .Any(node => RunsLaterOrRepeatedly(node, read)) &&
        !value.Evaluated()
            .OfType<IdentifierNameSyntax>()
            .Any(name =>
                new IsReassigned(
                    name,
                    Scope(statement),
                    model
                ).Holds()
            );

    private static bool FitsWithoutConversion(SemanticModel model, ExpressionSyntax value) =>
        model.GetTypeInfo(value) is { Type: { } own } typing &&
        SymbolEqualityComparer.Default.Equals(own, typing.ConvertedType);

    private static bool OccursInDisabledCode(LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        Scope(statement)
            .DescendantTrivia()
            .Any(trivia =>
                trivia.IsKind(SyntaxKind.DisabledTextTrivia) &&
                trivia.ToString()
                    .Contains(local.Identifier.ValueText)
            );

    private static IReadOnlyList<IdentifierNameSyntax> Reads(SemanticModel model, LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        Scope(statement)
            .DescendantNodes()
            .OfType<IdentifierNameSyntax>()
            .Where(name =>
                name.Identifier.ValueText == local.Identifier.ValueText &&
                SymbolEqualityComparer.Default.Equals(
                    model.GetSymbolInfo(name)
                        .Symbol,
                    model.GetDeclaredSymbol(local)
                )
            ).ToList();

    private static SyntaxNode Scope(LocalDeclarationStatementSyntax statement) =>
        statement.Ancestors()
            .First(node => node is not SwitchSectionSyntax);

    private static bool IsReachedOnce(LocalDeclarationStatementSyntax statement, ExpressionSyntax value, IdentifierNameSyntax read) =>
        StatementsUpToRead(statement, read) is { Count: > 0 } following &&
        following.Take(following.Count - 1)
            .All(IsAwaitlessDeclaration) &&
        !read.Ancestors()
            .TakeWhile(node => node != statement.Parent)
            .Any(node => RunsLaterOrRepeatedly(node, read) || node is BlockSyntax or TryStatementSyntax or LockStatementSyntax) &&
        !(new Awaits(value)
            .Holds() &&
        new Awaits(following[following.Count - 1])
            .Holds()
        );

    private static IReadOnlyList<StatementSyntax> StatementsUpToRead(LocalDeclarationStatementSyntax statement, IdentifierNameSyntax read) =>
        statement.Ancestors()
            .First()
            .ChildNodes()
            .OfType<StatementSyntax>()
            .Where(sibling => sibling.SpanStart > statement.SpanStart && sibling.SpanStart <= read.SpanStart)
            .ToList();

    private static bool IsAwaitlessDeclaration(StatementSyntax statement) =>
        statement is LocalDeclarationStatementSyntax declaration &&
        declaration.UsingKeyword.IsKind(SyntaxKind.None) &&
        !new Awaits(declaration)
            .Holds();

    private static bool RunsLaterOrRepeatedly(SyntaxNode node, IdentifierNameSyntax read) =>
        new IsNestedCallable(node)
            .Holds() ||
        node is WhileStatementSyntax or DoStatementSyntax or ForStatementSyntax or QueryExpressionSyntax ||
        node is CommonForEachStatementSyntax loop && !loop.Expression.Span.Contains(read.Span);

    private static bool NeedsVariable(SemanticModel model, ExpressionSyntax value, IdentifierNameSyntax read) =>
        read.Parent is AssignmentExpressionSyntax assignment && assignment.Left == read ||
        read.Parent is PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax or RefExpressionSyntax ||
        read.Parent is ArgumentSyntax argument && !argument.RefKindKeyword.IsKind(SyntaxKind.None) ||
        read.Ancestors()
            .OfType<InvocationExpressionSyntax>()
            .Any(call => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }) ||
        model.GetTypeInfo(value).Type is { IsValueType: true, IsReadOnly: false } && ChangesMember(read);

    private static bool ChangesMember(IdentifierNameSyntax read) =>
        read.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax } access && access.Expression == read ||
        read.Ancestors()
            .OfType<AssignmentExpressionSyntax>()
            .Any(assignment => assignment.Left.Span.Contains(read.Span));

    private static bool LanguageAllowsValue(ExpressionSyntax value, IdentifierNameSyntax read) =>
        !value.DescendantNodes()
            .Any(node => node is SingleVariableDesignationSyntax) &&
        !(
            read.Ancestors()
                .Any(node => node is InterpolationSyntax) &&
            value.ToString()
                .Any(sign => sign is '"' or '\'' or '\n')
        );

    private static bool KeepsEvaluationOrder(
        SemanticModel model,
        LocalDeclarationStatementSyntax statement,
        VariableDeclaratorSyntax local,
        ExpressionSyntax value,
        IdentifierNameSyntax read
    )
    {
        var between = EvaluatedBetween(statement, local, read)
            .ToList();
        return !between.Any(node =>
            new Assigns(node)
                .Holds()
        ) &&
            !(between.Any(node =>
                new Acts(node)
                    .Holds()
            ) && (new Acts(value)
                .Holds() ||
            new ReadsState(value, model)
                .Holds()
            )
            ) &&
            !(new Acts(value)
                .Holds() &&
            new IsSkippable(read, statement)
                .Holds()
            ) &&
            !(new Awaits(value)
                .Holds() &&
            IsInCompoundAssignment(read)
            );
    }

    private static IEnumerable<SyntaxNode> EvaluatedBetween(LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local, IdentifierNameSyntax read) =>
        statement.Declaration.Variables
            .SkipWhile(other => other != local)
            .Skip(1)
            .Concat(
                StatementsUpToRead(statement, read)
                    .SelectMany(following => following.Evaluated())
                    .Where(node => node.Span.End <= read.SpanStart)
            );

    private static bool IsInCompoundAssignment(IdentifierNameSyntax read) =>
        read.Ancestors()
            .Any(node => node is AssignmentExpressionSyntax && !node.IsKind(SyntaxKind.SimpleAssignmentExpression));
}
