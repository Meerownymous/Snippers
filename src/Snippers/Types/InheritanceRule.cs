using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports a class or a record with a base class of the code, an envelope below a class let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InheritanceRule() : RuleEnvelope(
    "SNIP1028_Inheritance",
    "A class inherits from an envelope alone",
    "'{0}' inherits from '{1}'. Compose it: hand it an object that does the work, or let a record repeat the values.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (
            symbol is { TypeKind: TypeKind.Class, BaseType: { TypeKind: TypeKind.Class } parent } &&
            new IsOfTheCode(parent.ContainingAssembly, context.Compilation, context.Options)
                .Holds() &&
            !IsWearableEnvelope(symbol, parent) &&
            !IsEnvelope(symbol)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    parent.Name
                )
            );
    }

    private static bool IsWearableEnvelope(INamedTypeSymbol symbol, INamedTypeSymbol parent) =>
        !symbol.IsRecord && IsEnvelope(parent);

    private static bool IsEnvelope(INamedTypeSymbol symbol) =>
        symbol is { IsAbstract: true, IsRecord: false } &&
        symbol.Name.EndsWith("Envelope", StringComparison.Ordinal);
}
