using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>
/// Rule that reports a "?" or ":" of a broken conditional unless it begins a line one level deeper, or two after a broken
/// chain.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConditionalLineRule() : RuleEnvelope(
    "SNIP2003_ConditionalLine",
    "A broken conditional begins a line with each of its signs",
    "This '{0}' belongs to the conditional starting on line {1}. Begin a line with it, {2} under line {1}.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var conditional in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ConditionalExpressionSyntax>()
                .Where(conditional =>
                    new SpansLines(conditional)
                        .Holds()
                )
        )
            foreach (var sign in new[] { conditional.QuestionToken, conditional.ColonToken })
                if (!new BeginsLine(sign)
                    .Holds() ||
                !HasItsDepth(sign, conditional, context.Options)
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            sign.GetLocation(),
                            sign.Text,
                            new LineNumber(conditional.GetFirstToken())
                                .Value(),
                            EndsAtOtherDepth(conditional, context.Options) ? "two levels" : "one level"
                        )
                    );
    }

    private static bool HasItsDepth(SyntaxToken sign, ConditionalExpressionSyntax conditional, AnalyzerOptions options) =>
        HoldsBrokenChain(conditional.Condition) &&
        new IsDeeper(sign, conditional.GetFirstToken(), 2, options)
            .Holds() ||
        !EndsAtOtherDepth(conditional, options) &&
        new IsDeeper(sign, conditional.GetFirstToken(), 1, options)
            .Holds();

    private static bool EndsAtOtherDepth(ConditionalExpressionSyntax conditional, AnalyzerOptions options) =>
        HoldsBrokenChain(conditional.Condition) &&
        !new IsDeeper(
            conditional.Condition.GetLastToken(),
            conditional.GetFirstToken(),
            0,
            options
        ).Holds();

    private static bool HoldsBrokenChain(ExpressionSyntax condition) =>
        condition.DescendantNodesAndSelf()
            .OfType<ExpressionSyntax>()
            .Any(end =>
                new AreBroken(new ChainLinks(end))
                    .Holds()
            );
}
