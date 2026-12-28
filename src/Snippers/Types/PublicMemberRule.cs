using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a public member that no interface defines, and a property that an interface declares.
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
        foreach (var member in ReportedMembers(symbol, context.Options))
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

    /// <summary>The properties of an interface, or the public members of a class or struct that no interface defines.</summary>
    private static IEnumerable<ISymbol> ReportedMembers(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        symbol.TypeKind switch
        {
            TypeKind.Interface => symbol.GetMembers()
                .OfType<IPropertySymbol>(),
            // A ref struct implements no interface before C# 13.
            TypeKind.Class or TypeKind.Struct when !symbol.IsRefLikeType => UndefinedMembers(symbol, options),
            _ => Enumerable.Empty<ISymbol>()
        };

    /// <summary>The public members of a class or struct that none of its interfaces defines.</summary>
    private static IEnumerable<ISymbol> UndefinedMembers(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        AuthoredMembers(symbol, options)
            .Where(member => IsOpen(member) && !IsFreeOfInterfaces(symbol, member))
            .Except(
                DefinedMembers(symbol),
                SymbolEqualityComparer.Default
            ).OfType<ISymbol>();

    private static bool IsOpen(ISymbol member) =>
        member.DeclaredAccessibility == Accessibility.Public && !member.IsImplicitlyDeclared && !member.IsOverride;

    /// <summary>Whether the member stands beside the interface: an extension method, a test, the start, an attribute's value.</summary>
    private static bool IsFreeOfInterfaces(INamedTypeSymbol symbol, ISymbol member) =>
        member is IMethodSymbol { IsExtensionMethod: true } ||
        new IsTest(member)
            .Holds() ||
        new IsEntryPoint(member)
            .Holds() ||
        member is IPropertySymbol or IFieldSymbol &&
        new IsAttribute(symbol)
            .Holds();

    /// <summary>The members that implement a member of one of its interfaces.</summary>
    private static IEnumerable<ISymbol> DefinedMembers(INamedTypeSymbol symbol) =>
        symbol.AllInterfaces
            .SelectMany(contract => contract.GetMembers())
            .Select(symbol.FindImplementationForInterfaceMember)
            .OfType<ISymbol>();

    /// <summary>The members that an author can add to a class or struct, and those of a record with behaviour.</summary>
    private static IEnumerable<ISymbol> AuthoredMembers(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        symbol.IsRecord
            ? new AuthoredBehaviour(symbol, options)
            : symbol.GetMembers()
                .Where(member =>
                    member is IMethodSymbol { MethodKind: MethodKind.Ordinary } or IPropertySymbol or IFieldSymbol or IEventSymbol
                );
}
