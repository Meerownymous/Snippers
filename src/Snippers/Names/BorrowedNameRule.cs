using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports a class that has the name of an interface, without the I, and doesn't implement it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BorrowedNameRule() : RuleEnvelope(
    "SNIP4015_BorrowedName",
    "A class doesn't borrow the name of an interface",
    "'{0}' reads like an {1}, and it doesn't implement {2}. Name it after what it is.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(started =>
    {
        var contracts = new CodeSymbols(started.Compilation, started.Options)
            .Where(IsTopLevelInterface)
            .ToLookup(contract => contract.Name);
        var importedSpaces = new ImportedNamespaces(started.Compilation)
            .ToImmutableArray();
        started.RegisterSymbolAction(
            symbol => Report(symbol, contracts, importedSpaces, descriptor),
            SymbolKind.NamedType
        );
    })
)
{
    private static void Report(
        SymbolAnalysisContext context,
        ILookup<string, INamedTypeSymbol> contracts,
        ImmutableArray<INamespaceSymbol> importedSpaces,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Symbol is INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct, ContainingType: not { } } symbol)
            foreach (var contract in
                contracts[$"I{symbol.Name}"]
                    .Concat(
                        importedSpaces.SelectMany(space => space.GetTypeMembers($"I{symbol.Name}"))
                    ).Where(contract =>
                        IsTopLevelInterface(contract)
                        && context.Compilation.IsSymbolAccessibleWithin(contract, context.Compilation.Assembly)
                        && symbol.AllInterfaces.All(implemented => implemented.Name != contract.Name)
                    ).Take(1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(symbol, context.Options)
                            .Value(),
                        symbol.Name,
                        contract.Name,
                        contract.ToDisplayString()
                    )
                );
    }

    private static bool IsTopLevelInterface(INamedTypeSymbol symbol) =>
        symbol is { TypeKind: TypeKind.Interface, ContainingType: not { } } &&
        symbol.Name != new BareName(symbol)
            .Value();
}
