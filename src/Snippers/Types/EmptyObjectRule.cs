using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a class or struct without members of its own, one that a list or a package names let pass.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EmptyObjectRule() : RuleEnvelope(
    "SNIP1008_EmptyObject",
    "An object carries data or behaviour",
    "'{0}' carries neither data nor behaviour. Give it what it is about, as Paid(Guid InvoiceId) does, or remove it.",
    DiagnosticSeverity.Warning,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (
            IsRoot(symbol) &&
            !Carries(symbol) &&
            !new IsTestClass(symbol)
                .Holds() &&
            !IsListed(symbol, context.Options) &&
            !IsWantedByPackage(symbol, context.Compilation, context.Options)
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

    /// <summary>Whether it is a class or struct that inherits from no other class.</summary>
    private static bool IsRoot(INamedTypeSymbol symbol) =>
        symbol.TypeKind is TypeKind.Class or TypeKind.Struct && !symbol.IsStatic && !symbol.IsImplicitlyDeclared &&
        symbol.BaseType?.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType;

    /// <summary>Whether the class holds anything beside its constructors, generated members included.</summary>
    private static bool Carries(INamedTypeSymbol symbol) =>
        symbol.GetMembers()
            .Any(member =>
                !member.IsImplicitlyDeclared &&
                member is IFieldSymbol or IPropertySymbol or IEventSymbol or IMethodSymbol
                {
                    MethodKind: not MethodKind.Constructor and not MethodKind.StaticConstructor
                }
            );

    private static bool IsListed(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        new ListedNames(
            options,
            new AuthoredLocation(symbol, options)
                .Value(),
            "snippers.empty_types"
        ).Contains(symbol.Name);

    /// <summary>Whether a package asks for the empty class, as xunit does for a collection of its tests.</summary>
    private static bool IsWantedByPackage(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new RoleGivingInterfaces(symbol.Interfaces)
            .Any(contract =>
                !new IsOfTheCode(contract.ContainingAssembly, compilation, options)
                    .Holds()
            );
}
