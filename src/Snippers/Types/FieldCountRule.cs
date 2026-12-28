using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports a class or a struct that declares more than four private fields.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FieldCountRule() : RuleEnvelope(
    "SNIP1029_FieldCount",
    "A class has at most four private fields",
    "'{0}' declares {1} private fields, and four are the most. Compose what belongs together into an object of its own.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private const int MAX_FIELDS = 4;

    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        var count = symbol.GetMembers()
            .OfType<IFieldSymbol>()
            .Count(field => IsAuthoredState(field, context.Options));
        if (
            count > MAX_FIELDS && !symbol.IsScriptClass &&
            !new IsTestClass(symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    count
                )
            );
    }

    private static bool IsAuthoredState(IFieldSymbol field, AnalyzerOptions options) =>
        field is { DeclaredAccessibility: Accessibility.Private, IsConst: false, IsImplicitlyDeclared: false } &&
        field.Locations.Any(location =>
            location.SourceTree is { } file &&
            !new IsGenerated(file, options)
                .Holds()
        );
}
