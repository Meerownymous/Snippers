using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// Rule that reports a class or struct without an interface that names its role, except for a record that only holds values.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceRequiredRule() : RuleEnvelope(
    "SNIP1003_InterfaceRequired",
    "A class implements an interface",
    "'{0}' implements no interface that names its role. Take one that stands and tells it apart, such as IEnumerable<T> for a list of things. Else a new one names a concept with room for two more forms, and an envelope is no such form.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (MayChooseInterface(symbol) &&
            !HasARole(symbol, context.Compilation, context.Options) &&
            !CarriesOnlyValues(symbol, context.Options) &&
            !new IsTestClass(symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name
                )
            );
    }

    private static bool MayChooseInterface(INamedTypeSymbol symbol) =>
        symbol.TypeKind is TypeKind.Class or TypeKind.Struct &&
        !symbol.IsStatic && !symbol.IsImplicitlyDeclared &&
        !symbol.IsRefLikeType &&
        !new IsAttribute(symbol)
            .Holds() &&
        !new HoldsEntryPoint(symbol)
            .Holds() &&
        !IsAnalyzer(symbol) &&
        !ExtendsDotNet(symbol);

    private static bool IsAnalyzer(INamedTypeSymbol symbol) =>
        new Lineage(symbol)
            .Any(ancestor => ancestor.ToDisplayString() == "Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer");

    private static bool ExtendsDotNet(INamedTypeSymbol symbol) =>
        symbol.TypeKind == TypeKind.Class &&
        new Lineage(symbol)
            .Skip(1)
            .TakeWhile(ancestor => ancestor.IsAbstract)
            .Any(ancestor =>
                new IsDotNetSigned(ancestor.ContainingAssembly)
                    .Holds()
            );

    private static bool HasARole(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new RoleGivingInterfaces(symbol.AllInterfaces)
            .Any() || IsOnlyDisposable(symbol, compilation, options);

    private static bool IsOnlyDisposable(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        OwnInterfaces(symbol, compilation, options)
            .Any() &&
        OwnInterfaces(symbol, compilation, options)
            .All(contract =>
                new IsDisposal(contract)
                    .Holds()
            );

    private static IEnumerable<INamedTypeSymbol> OwnInterfaces(
        INamedTypeSymbol symbol,
        Compilation compilation,
        AnalyzerOptions options
    ) =>
        new Lineage(symbol)
            .Where(ancestor =>
                new IsOfTheCode(ancestor.ContainingAssembly, compilation, options)
                    .Holds()
            ).SelectMany(ancestor => ancestor.Interfaces)
            .SelectMany(contract => contract.AllInterfaces.Prepend(contract));

    private static bool CarriesOnlyValues(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        symbol.IsRecord && !new AuthoredBehaviour(symbol, options)
            .Any();
}
