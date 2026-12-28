using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a class or struct without an interface that names its role, a record of values let pass.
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
        if (CanTakeARole(symbol) &&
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

    /// <summary>Whether the language leaves the class or struct the choice of an interface.</summary>
    private static bool CanTakeARole(INamedTypeSymbol symbol) =>
        symbol.TypeKind is TypeKind.Class or TypeKind.Struct &&
        !symbol.IsStatic && !symbol.IsImplicitlyDeclared &&
        // A ref struct implements no interface before C# 13.
        !symbol.IsRefLikeType &&
        !new IsAttribute(symbol)
            .Holds() &&
        !new HoldsEntryPoint(symbol)
            .Holds() &&
        !IsAnalyzer(symbol) &&
        !ExtendsDotNet(symbol);

    /// <summary>
    /// Whether the compiler loads the class as an analyzer or a suppressor, which it knows by the base class alone.
    /// </summary>
    private static bool IsAnalyzer(INamedTypeSymbol symbol) =>
        new Lineage(symbol)
            .Any(ancestor => ancestor.ToDisplayString() == "Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer");

    /// <summary>
    /// Whether the class derives from an abstract class of .NET itself, through abstract classes alone, which .NET
    /// knows the class by.
    /// </summary>
    private static bool ExtendsDotNet(INamedTypeSymbol symbol) =>
        // A struct derives from the abstract ValueType, and a struct is held to the rule.
        symbol.TypeKind == TypeKind.Class &&
        new Lineage(symbol)
            .Skip(1)
            // A concrete class does its work by itself, so a class below it adds a role of its own.
            .TakeWhile(ancestor => ancestor.IsAbstract)
            .Any(ancestor =>
                new IsDotNetSigned(ancestor.ContainingAssembly)
                    .Holds()
            );

    private static bool HasARole(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new RoleGivingInterfaces(symbol.AllInterfaces)
            .Any() || IsDisposableAlone(symbol, compilation, options);

    /// <summary>
    /// Whether IDisposable and IAsyncDisposable are the only interfaces that the class or a base class of the code
    /// declares.
    /// </summary>
    private static bool IsDisposableAlone(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        // The class stands for a stretch of code that a using ends. A base class of a library, such as the Hub of
        // SignalR, brings IDisposable beside the role that its framework knows the class by.
        OwnInterfaces(symbol, compilation, options)
            .Any() &&
        OwnInterfaces(symbol, compilation, options)
            .All(contract =>
                new IsDisposal(contract)
                    .Holds()
            );

    /// <summary>The interfaces of the class that it or a base class of the code declares, with those they bring.</summary>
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
