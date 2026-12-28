using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a class or struct with more than one interface, its base classes in the same project included.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceCountRule() : RuleEnvelope(
    "SNIP1002_InterfaceCount",
    "A class implements one interface",
    "'{0}' implements {1} interfaces. Split it into one class for each interface, or let one decorate the other.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        var count = new RoleGivingInterfaces(
            ProjectInterfaces(symbol)
        ).Count();
        if (symbol.TypeKind is TypeKind.Class or TypeKind.Struct && count > 1)
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    count
                )
            );
    }

    /// <summary>The interfaces that the class and its base classes in the same project declare, each once.</summary>
    private static IEnumerable<INamedTypeSymbol> ProjectInterfaces(INamedTypeSymbol symbol) =>
        new Lineage(symbol)
            .TakeWhile(ancestor => SymbolEqualityComparer.Default.Equals(ancestor.ContainingAssembly, symbol.ContainingAssembly))
            .SelectMany(ancestor => ancestor.Interfaces)
            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default);
}
