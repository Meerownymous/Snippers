using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>Rule that reports parentheses if the one plain value inside them is on its own line.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NeedlessBreakRule() : RuleEnvelope(
    "SNIP2007_NeedlessBreak",
    "One plain value stays on the line of its parentheses",
    "This '{0}' holds one plain value alone. Write the value and its closing sign on this line.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private const int LONGEST_TEXT_LINE = 120;

    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var sign in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .SelectMany(NeedlessOpenings)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    sign.GetLocation(),
                    sign.Text
                )
            );
    }

    private static IEnumerable<SyntaxToken> NeedlessOpenings(SyntaxNode node) =>
        node switch
        {
            TypeArgumentListSyntax { Arguments: { Count: 1 } names } list =>
                BrokenOpening(list.LessThanToken, names[0], list.GreaterThanToken),
            TypeParameterListSyntax { Parameters: { Count: 1 } names } list =>
                BrokenOpening(list.LessThanToken, names[0], list.GreaterThanToken),
            ArgumentListSyntax { Arguments: { Count: 1 } values } list when IsPlain(values[0].Expression) =>
                BrokenOpening(list.OpenParenToken, values[0], list.CloseParenToken),
            ParenthesizedExpressionSyntax group when IsPlain(group.Expression) =>
                BrokenOpening(group.OpenParenToken, group.Expression, group.CloseParenToken),
            IfStatementSyntax choice when IsPlain(choice.Condition) =>
                BrokenOpening(choice.OpenParenToken, choice.Condition, choice.CloseParenToken),
            WhileStatementSyntax loop when IsPlain(loop.Condition) =>
                BrokenOpening(loop.OpenParenToken, loop.Condition, loop.CloseParenToken),
            _ => []
        };

    private static IEnumerable<SyntaxToken> BrokenOpening(SyntaxToken opening, SyntaxNode value, SyntaxToken closing) =>
        new BeginsLine(value.GetFirstToken())
            .Holds() &&
        new BeginsLine(closing)
            .Holds() &&
        !SpansLines(value) &&
        !HoldsRemark(opening, value, closing) &&
        !IsLongText(opening, value)
            ? [opening]
            : [];

    private static bool SpansLines(SyntaxNode value) =>
        value.GetLocation()
            .GetLineSpan() is var span && span.StartLinePosition.Line != span.EndLinePosition.Line;

    private static bool IsPlain(ExpressionSyntax value) =>
        value switch
        {
            LiteralExpressionSyntax or NameSyntax or PredefinedTypeSyntax or ThisExpressionSyntax => true,
            BaseExpressionSyntax => true,
            MemberAccessExpressionSyntax access => IsPlain(access.Expression),
            InvocationExpressionSyntax { ArgumentList.Arguments.Count: 0 } call => IsPlain(call.Expression),
            ObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0, Initializer: null } => true,
            ImplicitObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0, Initializer: null } => true,
            _ => false
        };

    private static bool IsLongText(SyntaxToken opening, SyntaxNode value) =>
        value.DescendantNodesAndSelf()
            .Any(node => node.IsKind(SyntaxKind.StringLiteralExpression)) &&
        opening.GetLocation()
            .GetLineSpan()
            .EndLinePosition
            .Character + value.Span.Length > LONGEST_TEXT_LINE;

    private static bool HoldsRemark(SyntaxToken opening, SyntaxNode value, SyntaxToken closing) =>
        opening.TrailingTrivia.Concat(value.GetLeadingTrivia())
            .Concat(value.GetTrailingTrivia())
            .Concat(closing.LeadingTrivia)
            .Any(trivia =>
                trivia.IsDirective ||
                trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
                trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
            );
}
