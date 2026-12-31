using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Rule that reports a stored record that a listed interface takes or returns, even inside another record.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StoredRecordRule() : RuleEnvelope(
    "SNIP1032_StoredRecord",
    "A stored record stays behind its boundary",
    "'{0}' lets a stored record cross {1}: {2}. Copy the values that the caller needs into a record of its own.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        {
            var pathByStored = new Lazy<IReadOnlyDictionary<INamedTypeSymbol, string>>(() =>
                new StoredSymbols(start.Compilation, start.Options)
                    .ToDictionary<(INamedTypeSymbol Symbol, string Path), INamedTypeSymbol, string>(
                        stored => stored.Symbol,
                        stored => stored.Path,
                        SymbolEqualityComparer.Default
                    )
            );
            Func<IEnumerable<INamedTypeSymbol>, IEnumerable<string>> boundariesAsCrossings = boundaries =>
                new StoredCrossings(
                    boundaries,
                    pathByStored,
                    reached => IsOfTheCode(reached, start.Compilation, start.Options)
                );
            start.RegisterSymbolAction(
                symbol => ReportDeclaration(symbol, boundariesAsCrossings, descriptor),
                SymbolKind.NamedType
            );
            start.RegisterOperationAction(
                creation => ReportGenericCreation(creation, boundariesAsCrossings, descriptor),
                OperationKind.ObjectCreation
            );
        }
    )
)
{
    private static void ReportDeclaration(
        SymbolAnalysisContext context,
        Func<IEnumerable<INamedTypeSymbol>, IEnumerable<string>> boundariesAsCrossings,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Symbol is INamedTypeSymbol symbol)
        {
            var place = new AuthoredLocation(symbol, context.Options)
                .Value();
            var boundaries = Boundaries(symbol, place, context.Options)
                .Where(boundary => !IsReportedForParent(symbol, boundary))
                .ToArray();
            foreach (var crossing in boundariesAsCrossings(boundaries))
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, place, symbol.Name, boundaries[0].Name, crossing)
                );
        }
    }

    private static void ReportGenericCreation(
        OperationAnalysisContext context,
        Func<IEnumerable<INamedTypeSymbol>, IEnumerable<string>> boundariesAsCrossings,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Operation is IObjectCreationOperation { Type: INamedTypeSymbol { IsGenericType: true } symbol } creation)
        {
            var place = creation.Syntax.GetLocation();
            var boundaries = Boundaries(symbol, place, context.Options)
                .Where(boundary => !Declares(symbol, boundary))
                .ToArray();
            var inner = creation.Arguments
                .Select(argument => argument.Parameter?.Type)
                .OfType<INamedTypeSymbol>()
                .Where(contract => IsBoundary(contract, place, context.Options));
            foreach (var crossing in
                boundariesAsCrossings(boundaries)
                    .Except(
                        boundariesAsCrossings(inner)
                    )
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, place, symbol.Name, boundaries[0].Name, crossing)
                );
        }
    }

    private static IEnumerable<INamedTypeSymbol> Boundaries(INamedTypeSymbol symbol, Location place, AnalyzerOptions options) =>
        symbol.AllInterfaces
            .Where(contract => IsBoundary(contract, place, options));

    private static bool IsBoundary(INamedTypeSymbol contract, Location place, AnalyzerOptions options) =>
        contract.IsGenericType
        && new ListedNames(options, place, "snippers.boundary_interfaces")
            .Contains(contract.Name);

    private static bool IsReportedForParent(INamedTypeSymbol symbol, INamedTypeSymbol boundary) =>
        new Lineage(symbol)
            .Skip(1)
            .Concat(symbol.AllInterfaces)
            .Where(parent => SymbolEqualityComparer.Default.Equals(parent.ContainingAssembly, symbol.ContainingAssembly))
            .Any(parent => Declares(parent, boundary));

    private static bool Declares(INamedTypeSymbol symbol, INamedTypeSymbol boundary) =>
        symbol.OriginalDefinition
            .AllInterfaces
            .Contains(boundary, SymbolEqualityComparer.Default);

    private static bool IsOfTheCode(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
            .Holds();
}
