using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Flow;

/// <summary>Rule that reports every await in an expression after the first one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SingleAwaitRule() : RuleEnvelope(
    "SNIP3004_SingleAwait",
    "An expression carries one await",
    "This expression awaits once already. Give the first answer a name in a line of its own.",
    DiagnosticSeverity.Error,
    new NodeInspection<AwaitExpressionSyntax>(
        Report,
        SyntaxKind.AwaitExpression
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, AwaitExpressionSyntax pause, DiagnosticDescriptor descriptor)
    {
        if (HasEarlierPause(pause))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    pause.AwaitKeyword.GetLocation()
                )
            );
    }

    private static bool HasEarlierPause(AwaitExpressionSyntax pause) =>
        WholeExpression(pause)
            .DescendantNodesAndSelf(node =>
                !new IsNestedCallable(node)
                    .Holds()
            ).OfType<AwaitExpressionSyntax>()
            .Any(other => other.SpanStart < pause.SpanStart && !AreAlternatives(other, pause));

    private static SyntaxNode WholeExpression(AwaitExpressionSyntax pause) =>
        pause.AncestorsAndSelf()
            .TakeWhile(node =>
                node is not (StatementSyntax or ArrowExpressionClauseSyntax or EqualsValueClauseSyntax) &&
                !new IsNestedCallable(node)
                    .Holds()
            ).Last();

    private static bool AreAlternatives(AwaitExpressionSyntax first, AwaitExpressionSyntax second) =>
        first.AncestorsAndSelf()
            .First(node => node.Span.Contains(second.Span)) switch
        {
            ConditionalExpressionSyntax choice => !choice.Condition.Span.Contains(first.Span),
            SwitchExpressionSyntax choice => !choice.GoverningExpression.Span.Contains(first.Span),
            _ => false
        };
}
