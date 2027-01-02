using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>Rule that reports a step that shares its line with another one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StepLineRule() : RuleEnvelope(
    "SNIP2005_StepLine",
    "A line holds one step",
    "A step shares this line with another one. Begin a new line with '{0}'.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSemanticModelAction(file => Report(file, descriptor))
)
{
    private static void Report(SemanticModelAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var token in
            new CrowdedTokens(context.SemanticModel)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    token.GetLocation(),
                    FirstLine(token.Text)
                )
            );
    }

    private static string FirstLine(string text) =>
        text.Split('\r', '\n')
            .First();

    /// <summary>Each token of a file that begins a step and shares its line with something before it.</summary>
    private sealed class CrowdedTokens(SemanticModel file) : IEnumerable<SyntaxToken>
    {
        public IEnumerator<SyntaxToken> GetEnumerator() =>
            file.SyntaxTree
                .GetRoot()
                .DescendantNodesAndSelf(node => !IsOnePiece(node))
                .SelectMany(LineStarts)
                .Where(token =>
                    !new BeginsLine(token)
                        .Holds()
                ).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private static bool IsOnePiece(SyntaxNode node) =>
            node is InterpolatedStringExpressionSyntax or AttributeListSyntax;

        private IEnumerable<SyntaxToken> LineStarts(SyntaxNode node) =>
            node switch
            {
                ArgumentListSyntax list => ArgumentStarts(list.Arguments),
                CollectionExpressionSyntax collection => ItemStarts(collection.Elements),
                LambdaExpressionSyntax { ExpressionBody: { } body } => BodyStarts(body),
                ArrowExpressionClauseSyntax arrow => BodyStarts(arrow.Expression),
                CommonForEachStatementSyntax loop => SourceStarts(loop.Expression),
                ExpressionSyntax end => LaterCallSigns(end),
                _ => []
            };

        private IEnumerable<SyntaxToken> ArgumentStarts(IReadOnlyList<ArgumentSyntax> arguments) =>
            ItemStarts(arguments)
                .Skip(
                    BeginsWithText(arguments) ? 1 : 0
                );

        private bool BeginsWithText(IReadOnlyList<ArgumentSyntax> arguments) =>
            arguments.Count > 1 &&
            IsText(arguments[0].Expression);

        private bool IsText(ExpressionSyntax argument) =>
            file.GetTypeInfo(argument).Type is { SpecialType: SpecialType.System_String } &&
            !IsRaw(argument) &&
            !new SpansLines(argument)
                .Holds() &&
            new IsOneStep(argument)
                .Holds();

        private static bool IsRaw(ExpressionSyntax argument) =>
            argument.GetFirstToken()
                .Text
                .TrimStart('$')
                .StartsWith("\"\"\"");

        private static IEnumerable<SyntaxToken> ItemStarts(IReadOnlyList<SyntaxNode> items) =>
            items.Any(item =>
                new StepDepth(item)
                    .Value() > 0
            ) && !MayShareLine(items)
                    ? items.Select(item => item.GetFirstToken())
                    : [];

        private static bool MayShareLine(IReadOnlyList<SyntaxNode> items) =>
            items.Count == 1 &&
            (
                items[0] is ArgumentSyntax { Expression: AnonymousFunctionExpressionSyntax } ||
                new IsOneStep(items[0])
                    .Holds()
            );

        private static IEnumerable<SyntaxToken> SourceStarts(ExpressionSyntax source) =>
            new SpansLines(source)
                .Holds()
                    ? [Start(source)]
                    : BodyStarts(source);

        private static IEnumerable<SyntaxToken> BodyStarts(ExpressionSyntax body) =>
            HoldsSeveralSteps(body)
                ? [Start(body)]
                : [];

        private static bool HoldsSeveralSteps(ExpressionSyntax body) =>
            new StepDepth(body)
                .Value() > 1 ||
            new Steps(body)
                .Value() > 1;

        private static SyntaxToken Start(ExpressionSyntax body) =>
            body is AwaitExpressionSyntax wait &&
            !new BeginsLine(wait.AwaitKeyword)
                .Holds()
                    ? wait.Expression.GetFirstToken()
                    : body.GetFirstToken();

        private static IEnumerable<SyntaxToken> LaterCallSigns(ExpressionSyntax end) =>
            new ChainLinks(end)
                .Where(link =>
                    link.IsLaterCall &&
                    !new IsSpelledOut(link.Start)
                        .Holds() &&
                    !new FollowsClosingLine(link.Sign)
                        .Holds()
                ).Select(link => link.Sign);
    }
}
