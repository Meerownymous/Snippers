using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>
/// A rule that reports an expression body whose "=&gt;" begins a line, whose "await" is below it, or whose broken chain
/// or conditional shares its line.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ExpressionBodyLineRule() : RuleEnvelope(
    "SNIP2004_ExpressionBodyLine",
    "A broken expression body begins below its arrow",
    "{0}",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var body in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ArrowExpressionClauseSyntax>()
        )
            if (FitsOnLineAbove(body.ArrowToken))
                Report(context, descriptor, body.ArrowToken, "End the line above with this '=>'.");
            else if (body.Expression is AwaitExpressionSyntax wait && FitsOnLineAbove(wait.AwaitKeyword))
                Report(context, descriptor, wait.AwaitKeyword, "Put this 'await' behind its '=>'.");
            else if (IsBrokenBehindArrow(body.Expression))
                Report(
                    context,
                    descriptor,
                    WithoutAwait(body.Expression)
                        .GetFirstToken(),
                    "This body spans lines. Begin a line with it, under its '=>'."
                );
    }

    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor, SyntaxToken token, string advice) =>
        context.ReportDiagnostic(
            Diagnostic.Create(descriptor, token.GetLocation(), advice)
        );

    private static bool FitsOnLineAbove(SyntaxToken token) =>
        new BeginsLine(token)
            .Holds() &&
        !new FollowsDirective(token)
            .Holds();

    private static bool IsBrokenBehindArrow(ExpressionSyntax body) =>
        IsBroken(body) &&
        !new BeginsLine(
            WithoutAwait(body)
        ).Holds();

    private static bool IsBroken(ExpressionSyntax body) =>
        body is ConditionalExpressionSyntax conditional
            ? new SpansLines(conditional)
                .Holds()
            : new AreBroken(
                new ChainLinks(
                    WithoutAwait(body)
                )
            ).Holds();

    private static ExpressionSyntax WithoutAwait(ExpressionSyntax body) =>
        body is AwaitExpressionSyntax wait ? wait.Expression : body;
}
