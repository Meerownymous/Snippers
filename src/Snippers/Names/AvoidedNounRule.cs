using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>
/// A rule that reports a class, an interface or the like whose name ends in Handler, Producer, Factory, Manager, Service or Helper.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AvoidedNounRule() : RuleEnvelope(
    "SNIP4007_AvoidedNoun",
    "Nothing is named Handler, Producer, Factory, Manager, Service or Helper",
    "'{0}' ends in '{1}', which leaves open what it is. Name it for that: the noun of its interface, with what sets it apart in front.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        foreach (var noun in
            new[] { "Handler", "Producer", "Factory", "Manager", "Service", "Helper" }
                .Where(noun => symbol.Name.EndsWith(noun, StringComparison.Ordinal) && !IsOfEvent(symbol))
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    noun
                )
            );
    }

    /// <summary>Whether it is the delegate of an event, for which .NET asks for this ending.</summary>
    private static bool IsOfEvent(INamedTypeSymbol symbol) =>
        symbol.TypeKind == TypeKind.Delegate && symbol.Name.EndsWith("EventHandler", StringComparison.Ordinal);
}
