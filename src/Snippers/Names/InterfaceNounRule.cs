using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports a class that has the same name as its interface or doesn't include the interface's noun.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceNounRule() : RuleEnvelope(
    "SNIP4001_InterfaceNoun",
    "A class carries a word of its own and the noun of its interface",
    "'{0}' implements {1}. Give its name the word '{2}', spelled like this, and a word for what is special about it.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        var place = new AuthoredLocation(symbol, context.Options)
            .Value();
        if (symbol.TypeKind == TypeKind.Class)
            foreach (var contract in
                OutermostInterfaces(symbol)
                    .Where(contract =>
                        GivesNoun(contract)
                        && !IsNamedAfter(symbol, contract)
                        && !IsBroughtByPackage(symbol, contract, context.Compilation, context.Options)
                        && !new ListedNames(context.Options, place, "snippers.interfaces_without_noun")
                            .Contains(contract.Name)
                    ).GroupBy(Noun)
                    .Select(sharingNoun => sharingNoun.First())
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        place,
                        symbol.Name,
                        contract.Name,
                        Noun(contract)
                    )
                );
    }

    private static IEnumerable<INamedTypeSymbol> OutermostInterfaces(INamedTypeSymbol symbol) =>
        symbol.AllInterfaces
            .Where(contract =>
                contract.TypeKind == TypeKind.Interface
                && !symbol.AllInterfaces.Any(other =>
                    other.AllInterfaces.Contains(contract, SymbolEqualityComparer.Default)
                )
            );

    private static bool GivesNoun(INamedTypeSymbol contract) =>
        !IsGeneral(contract)
        && !contract.Name.EndsWith("able", StringComparison.Ordinal)
        && Noun(contract) is not ("" or "Handler" or "Producer" or "Factory" or "Manager" or "Service" or "Helper");

    private static bool IsGeneral(INamedTypeSymbol contract) =>
        contract.ContainingNamespace
            .ToDisplayString()
            .Split('.')[0] is "System" or "Xunit";

    private static bool IsNamedAfter(INamedTypeSymbol symbol, INamedTypeSymbol contract) =>
        symbol.Name != new BareName(contract)
            .Value()
        && new NameWords(symbol.Name)
            .Contains(
                Noun(contract)
            );

    private static bool IsBroughtByPackage(
        INamedTypeSymbol symbol,
        INamedTypeSymbol contract,
        Compilation compilation,
        AnalyzerOptions options
    ) =>
        !new Lineage(symbol)
            .TakeWhile(ancestor =>
                new IsOfTheCode(ancestor.ContainingAssembly, compilation, options)
                    .Holds()
            ).Any(ancestor => ancestor.Interfaces.Contains(contract, SymbolEqualityComparer.Default))
        && !new Lineage(symbol)
            .First(ancestor =>
                !new IsOfTheCode(ancestor.ContainingAssembly, compilation, options)
                    .Holds()
            ).Name
            .EndsWith("Envelope", StringComparison.Ordinal);

    private static string Noun(INamedTypeSymbol contract) =>
        new NameWords(
            new BareName(contract)
                .Value()
        ).DefaultIfEmpty(string.Empty)
            .Last();
}
