using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports a class or a record with a base class of the code, an envelope below a class let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InheritanceRule() : RuleEnvelope(
    "STRICT1028",
    "A class inherits from an envelope alone",
    "'{0}' inherits from '{1}'. Compose it: hand it an object that does the work, or let a record repeat the values.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (
            type is { TypeKind: TypeKind.Class, BaseType: { TypeKind: TypeKind.Class } parent } &&
            new IsOfTheCode(parent.ContainingAssembly, context.Compilation, context.Options).Holds() &&
            !IsWorn(type, parent) &&
            // STRICT4010 reports an envelope with a base class.
            !IsEnvelope(type)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(type, context.Options).Value(),
                    type.Name,
                    parent.Name
                )
            );
    }

    /// <summary>Whether the base class is an envelope that a class may wear.</summary>
    private static bool IsWorn(INamedTypeSymbol type, INamedTypeSymbol parent) =>
        !type.IsRecord && IsEnvelope(parent);

    private static bool IsEnvelope(INamedTypeSymbol type) =>
        type is { IsAbstract: true, IsRecord: false } &&
        type.Name.EndsWith("Envelope", StringComparison.Ordinal);
}
