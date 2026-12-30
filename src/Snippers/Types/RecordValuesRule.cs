using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports one of your own interfaces if a record holds it, directly or as an element.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RecordValuesRule() : RuleEnvelope(
    "SNIP1011_RecordValues",
    "A record holds values",
    "'{0}.{1}' holds '{2}', an interface that stands for behaviour. Hand the record the values that the object answers, or make '{0}' a class.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (symbol.IsRecord)
            foreach (var member in symbol.GetMembers())
                foreach (var behaving in
                    HeldSymbols(member)
                        .Where(part => IsBehaving(part, context.Compilation, context.Options))
                        .Take(1)
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            new AuthoredLocation(member, context.Options)
                                .Value(),
                            symbol.Name,
                            member.Name,
                            behaving.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                        )
                    );
    }

    private static IEnumerable<ITypeSymbol> HeldSymbols(ISymbol member) =>
        member switch
        {
            { IsStatic: true } or { CanBeReferencedByName: false } => [],
            IPropertySymbol property => ValueParts(property.Type),
            IFieldSymbol field => ValueParts(field.Type),
            _ => []
        };

    private static IEnumerable<ITypeSymbol> ValueParts(ITypeSymbol symbol) =>
        (
            symbol switch
            {
                IArrayTypeSymbol array => ValueParts(array.ElementType),
                INamedTypeSymbol named => named.TypeArguments.SelectMany(ValueParts),
                _ => Array.Empty<ITypeSymbol>()
            }
        ).Prepend(symbol);

    private static bool IsBehaving(ITypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        symbol.TypeKind == TypeKind.Interface &&
        new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
            .Holds();
}
