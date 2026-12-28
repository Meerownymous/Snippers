using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports every ?? and every ??=.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CoalescingRule() : RuleEnvelope(
    "SNIP1023_Coalescing",
    "No ?? stands in for a missing value",
    "Drop the '{0}', for it hides a null in place of handling it. Name the missing case where the value comes from, with a OneOf for example.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterSyntaxNodeAction(
            expression => Report(expression, "??", descriptor),
            SyntaxKind.CoalesceExpression
        );
        context.RegisterSyntaxNodeAction(
            assignment => Report(assignment, "??=", descriptor),
            SyntaxKind.CoalesceAssignmentExpression
        );
    }
)
{
    private static void Report(SyntaxNodeAnalysisContext context, string sign, DiagnosticDescriptor descriptor) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                descriptor,
                context.Node.GetLocation(),
                sign
            )
        );
}
