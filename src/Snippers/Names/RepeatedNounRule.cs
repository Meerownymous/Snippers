using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports an extension method that ends in the noun of the object it extends.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RepeatedNounRule() : RuleEnvelope(
    "SNIP4014_RepeatedNoun",
    "An extension method leaves out the noun of its object",
    "'{0}' repeats a noun that the object already has. Call it '{1}', as in posts.Cached() on an IPosts.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        foreach (var method in
            symbol.GetMembers()
                .OfType<IMethodSymbol>()
                .Where(member => member.IsExtensionMethod)
        )
            if (
                new UnrepeatedName(method)
                    .Value() is var shorter &&
                shorter != method.Name
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(method, context.Options)
                            .Value(),
                        method.Name,
                        shorter
                    )
                );
    }
}
