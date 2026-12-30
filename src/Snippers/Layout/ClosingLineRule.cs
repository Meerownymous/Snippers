using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>Rule that reports a "." or "?." that begins the line right after a line of only closing brackets.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClosingLineRule() : RuleEnvelope(
    "SNIP2006_ClosingLine",
    "A call follows the closing line before it",
    "The line above ends with closing signs alone. Put this '{0}' behind their '{1}'.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var sign in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantTokens()
                .Where(BeginsBelowClosingLine)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    sign.GetLocation(),
                    sign.Text,
                    sign.GetPreviousToken().Text
                )
            );
    }

    private static bool BeginsBelowClosingLine(SyntaxToken token) =>
        (token.IsKind(SyntaxKind.DotToken) || token.Parent is ConditionalAccessExpressionSyntax) &&
        new IsBelowClosingLine(token)
            .Holds();
}
