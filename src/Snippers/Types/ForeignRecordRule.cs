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
            foreach (var (verb, record, mistake) in
                new ShapedBoundaries(symbol, place, context.Options)
                    .SelectMany(boundary =>
                        Foreign(symbol, boundary, new BoundaryInputs(boundary), context.Options)
                            .Select(record => ("takes", record, $"is declared elsewhere. Nest a record '{inputName}' in '{symbol.Name}' for what it takes"))
                            .Concat(
                                Misnamed(symbol, boundary, inputName)
                                    .Select(record => ("takes", record, $"has another name than '{inputName}'. Rename it"))
                            ).Concat(
                                Foreign(symbol, boundary, new BoundaryResults(boundary), context.Options)
                                    .Select(record => ("returns", record, $"is declared elsewhere. Nest a record in '{symbol.Name}' for what it returns"))
                            )
                    ).Distinct()
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, place, symbol.Name, verb, record, mistake)
                );
        }
    }

    private static IEnumerable<string> Foreign(
        INamedTypeSymbol symbol,
        INamedTypeSymbol boundary,
        IEnumerable<ITypeSymbol> arguments,
        AnalyzerOptions options
    ) =>
        arguments.SelectMany(argument => new NamedParts(argument))
            .Where(part =>
                new IsDataRecord(part, symbol.ContainingAssembly)
                    .Holds()
                && !SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, symbol)
                && !IsOfDecorated(part, boundary, options)
            ).Select(part => part.Name);

    private static IEnumerable<string> Misnamed(INamedTypeSymbol symbol, INamedTypeSymbol boundary, string inputName) =>
        new BoundaryInputs(boundary)
            .SelectMany(argument => new NamedParts(argument))
            .Where(part =>
                part.TypeKind != TypeKind.Enum
                && part.Name != inputName
                && SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, symbol)
            ).Select(part => part.Name);

    private static bool IsOfDecorated(INamedTypeSymbol part, INamedTypeSymbol boundary, AnalyzerOptions options) =>
        new[] { part.ContainingType }
            .OfType<INamedTypeSymbol>()
            .SelectMany(owner =>
                new ListedBoundaries(
                    owner,
                    new AuthoredLocation(owner, options)
                        .Value(),
                    options
                )
            ).Any(other =>
                new BoundaryInputs(other)
                    .SequenceEqual(new BoundaryInputs(boundary), SymbolEqualityComparer.Default)
                && new BoundaryResults(other)
                    .SequenceEqual(new BoundaryResults(boundary), SymbolEqualityComparer.Default)
            );
}
