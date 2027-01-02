using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>
/// Rule that reports, in a broken chain, a later call that shares its line and a "." at the wrong depth.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ChainLineRule() : RuleEnvelope(
    "SNIP2002_ChainLine",
    "A broken chain takes a line for each further call",
    "This '{0}' belongs to the chain starting on line {1}. Begin a line with it, {2} under line {1}.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var chain in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ExpressionSyntax>()
                .Select(end => new ChainLinks(end))
                .Where(chain =>
                    new AreBroken(chain)
                        .Holds()
                )
        )
            foreach (var (sign, start, isLaterCall) in chain)
                if (
                    new BeginsLine(sign)
                        .Holds()
                            ? IsMisplaced(sign, start, context.Options)
                            : isLaterCall && SharesLine(sign)
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            sign.GetLocation(),
                            sign.Text,
                            new LineNumber(start.GetFirstToken())
                                .Value(),
                            Levels(start) == 2 ? "two levels" : "one level"
                        )
                    );
    }

    private static bool IsMisplaced(SyntaxToken sign, ExpressionSyntax start, AnalyzerOptions options) =>
        !new IsBelowClosingLine(sign)
            .Holds() &&
        !HasItsDepth(sign, start, options);

    private static bool SharesLine(SyntaxToken sign) =>
        !new FollowsClosingLine(sign)
            .Holds();

    private static bool HasItsDepth(SyntaxToken sign, ExpressionSyntax start, AnalyzerOptions options) =>
        start is LiteralExpressionSyntax or InterpolatedStringExpressionSyntax &&
        new SpansLines(start)
            .Holds() ||
        new IsDeeper(
            sign,
            start.GetFirstToken(),
            Levels(start),
            options
        ).Holds();

    private static int Levels(ExpressionSyntax start) =>
        new SharesConditionLine(start)
            .Holds()
                ? 2
                : 1;
}
