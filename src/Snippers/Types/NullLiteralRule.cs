using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports every null literal but the one that meets a third-party API at once.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullLiteralRule() : RuleEnvelope(
    "SNIP1016_NullLiteral",
    "The code holds no null",
    "Name the missing case in place of 'null', with a OneOf for example. Turn the null of a third-party API into that case in the expression that calls it. Where the rule does not see the API, name it in a comment, wrap the one statement in '#pragma warning disable SNIP1016_NullLiteral' and ask the maintainer to approve the file in snippers.exceptions.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        literal => Report(literal, descriptor),
        SyntaxKind.NullLiteralExpression
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        // Code that does not compile may hold a null without an operation.
        if (context.SemanticModel.GetOperation(context.Node, context.CancellationToken) is not { } given
            || !new IsThirdPartyNull(given, context.Compilation, context.Options)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Node.GetLocation()
                )
            );
    }
}
