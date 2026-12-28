using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>
/// A rule that reports a method that gives back what it is handed and whose name repeats that, the change left out.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EchoingMethodRule() : RuleEnvelope(
    "SNIP4006_EchoingMethod",
    "A method that gives back what it is handed names the change",
    "'{0}' repeats what its signature says. Name what happens to the argument by a participle, as in moderation.Moderated(posts).",
    DiagnosticSeverity.Error,
    new SymbolInspection<IMethodSymbol>(
        Report,
        SymbolKind.Method
    )
)
{
    private static void Report(SymbolAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        var place = new AuthoredLocation(method, context.Options)
            .Value();
        if (Echoes(method)
            && !new IsImposed(method)
                .Holds()
            && !new ListedNames(context.Options, place, "snippers.echoing_methods")
                .Contains(method.Name)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, place, method.Name)
            );
    }

    private static bool Echoes(IMethodSymbol method) =>
        Awaited(method.ReturnType) is var result
        && method.Name == new BareName(result)
            .Value()
        && method.Parameters.Any(parameter => SymbolEqualityComparer.Default.Equals(parameter.Type, result));

    /// <summary>What a task yields, or the symbol itself where it is no task.</summary>
    private static ITypeSymbol Awaited(ITypeSymbol result) =>
        result is INamedTypeSymbol { Name: "Task" or "ValueTask", Arity: 1 } task
            ? task.TypeArguments[0]
            : result;
}
