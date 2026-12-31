using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports a class whose input or result is a record that isn't nested in it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ForeignRecordRule() : RuleEnvelope(
    "SNIP1035_ForeignRecord",
    "A use case declares its own input and outcome",
    "'{0}' {1} '{2}', which {3}.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(symbol => Report(symbol, descriptor), SymbolKind.NamedType)
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol is INamedTypeSymbol symbol)
        {
            var place = new AuthoredLocation(symbol, context.Options)
                .Value();
            var inputName = string.Join(
                ",",
                new ListedNames(context.Options, place, "snippers.input_name")
            );
            var unions = new ListedNames(context.Options, place, "snippers.union_types")
                .ToArray();
            foreach (var (verb, record, mistake) in
                new ShapedBoundaries(symbol, place, context.Options)
                    .Where(boundary =>
                        !new IsDecorator(symbol, boundary, unions, context.Options)
                            .Holds()
                    ).SelectMany(boundary =>
                        Foreign(symbol, new BoundaryInputs(boundary, unions))
                            .Select(record => ("takes", record, $"is declared elsewhere. Nest a record '{inputName}' in '{symbol.Name}' for what it takes"))
                            .Concat(
                                Misnamed(symbol, new BoundaryInputs(boundary, unions), inputName)
                                    .Select(record => ("takes", record, $"has another name than '{inputName}'. Rename it"))
                            ).Concat(
                                Foreign(symbol, new BoundaryResults(boundary, unions))
                                    .Select(record => ("returns", record, $"is declared elsewhere. Nest a record in '{symbol.Name}' for what it returns{UnionHint(boundary)}"))
                            )
                    ).Distinct()
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, place, symbol.Name, verb, record, mistake)
                );
        }
    }

    private static string UnionHint(INamedTypeSymbol boundary) =>
        string.Concat(
            boundary.TypeArguments
                .Skip(boundary.Arity - 1)
                .OfType<INamedTypeSymbol>()
                .Where(result =>
                    new IsUnion(result)
                        .Holds()
                ).Select(_ => ". In a union, the result is the first case")
        );

    private static IEnumerable<string> Foreign(INamedTypeSymbol symbol, IEnumerable<INamedTypeSymbol> parts) =>
        parts.Where(part =>
            new IsDataRecord(part, symbol.ContainingAssembly)
                .Holds()
            && !IsNestedInLineage(part, symbol)
        ).Select(part => part.Name);

    private static IEnumerable<string> Misnamed(INamedTypeSymbol symbol, IEnumerable<INamedTypeSymbol> parts, string inputName) =>
        parts.Where(part =>
            part.TypeKind != TypeKind.Enum
            && part.Name != inputName
            && SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, symbol)
        ).Select(part => part.Name);

    private static bool IsNestedInLineage(INamedTypeSymbol part, INamedTypeSymbol symbol) =>
        new Lineage(symbol)
            .Any(ancestor => SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, ancestor.OriginalDefinition));
}
