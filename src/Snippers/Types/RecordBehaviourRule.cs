using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports a record in which the author wrote a method, an operator or a property with a body.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RecordBehaviourRule() : RuleEnvelope(
    "SNIP1009_RecordBehaviour",
    "A record is pure data",
    "'{0}' is a record with behaviour. Move the behaviour into a class with an interface, and leave the record its values.",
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
            symbol.IsRecord &&
            new AuthoredBehaviour(symbol, context.Options)
                .Any(member =>
                    !new IsPlatformMember(member, context.Compilation, context.Options)
                        .Holds()
                )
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
}
