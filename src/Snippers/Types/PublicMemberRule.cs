using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// Rule that reports a public member that no interface defines, and a property that an interface declares.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PublicMemberRule() : RuleEnvelope(
    "SNIP1010_PublicMember",
    "A public member is defined by an interface",
    "'{0}.{1}' {2}",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        foreach (var member in ReportedMembers(symbol, context.Compilation, context.Options))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(member, context.Options)
                        .Value(),
                    symbol.Name,
                    member.Name,
                    Advice(symbol, member)
                )
            );
    }

    private static string Advice(INamedTypeSymbol symbol, ISymbol member) =>
        (symbol, member) switch
        {
            ({ TypeKind: TypeKind.Interface }, _) =>
                "is a property of an interface. Declare a method that does what its callers need.",
            ({ IsRecord: true }, _) =>
                "gives a record public behaviour. Move it into a class with an interface that declares it.",
            (_, IMethodSymbol) =>
                "is public, and no interface defines it. Declare it in the interface of its class, or make it private.",
            _ =>
                "shows what its object holds. Keep the value private, and let the interface declare a method that works with it."
        };

    private static IEnumerable<ISymbol> ReportedMembers(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        symbol.TypeKind switch
        {
            TypeKind.Interface => symbol.GetMembers()
                .OfType<IPropertySymbol>(),
            TypeKind.Class or TypeKind.Struct when !symbol.IsRefLikeType => UndefinedMembers(symbol, compilation, options),
            _ => Enumerable.Empty<ISymbol>()
        };

    private static IEnumerable<ISymbol> UndefinedMembers(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        AuthoredMembers(symbol, options)
            .Where(member => IsOpen(member) && !NeedsNoInterface(symbol, member, compilation))
            .Except(
                InterfaceDefinedMembers(symbol),
                SymbolEqualityComparer.Default
            ).OfType<ISymbol>();

    private static bool IsOpen(ISymbol member) =>
        member.DeclaredAccessibility == Accessibility.Public && !member.IsImplicitlyDeclared && !member.IsOverride;

    private static bool NeedsNoInterface(INamedTypeSymbol symbol, ISymbol member, Compilation compilation) =>
        member is IMethodSymbol { IsExtensionMethod: true } ||
        new IsTest(member)
            .Holds() ||
        new IsEntryPoint(member)
            .Holds() ||
        member is IMethodSymbol &&
        new IsAssertClass(symbol, compilation)
            .Holds() ||
        member is IPropertySymbol or IFieldSymbol &&
        new IsAttribute(symbol)
            .Holds();

    private static IEnumerable<ISymbol> InterfaceDefinedMembers(INamedTypeSymbol symbol) =>
        symbol.AllInterfaces
            .SelectMany(contract => contract.GetMembers())
            .Select(symbol.FindImplementationForInterfaceMember)
            .OfType<ISymbol>();

    private static IEnumerable<ISymbol> AuthoredMembers(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        symbol.IsRecord
            ? new AuthoredBehaviour(symbol, options)
            : symbol.GetMembers()
                .Where(member =>
                    member is IMethodSymbol { MethodKind: MethodKind.Ordinary } or IPropertySymbol or IFieldSymbol or IEventSymbol
                );
}
