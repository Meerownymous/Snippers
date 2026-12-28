using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>A rule that reports an abstract class called an envelope without the interface of its name, or with a base class.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EnvelopeNameRule() : RuleEnvelope(
    "SNIP4010_EnvelopeName",
    "An envelope is named for the interface it implements",
    "'{0}' is called an envelope, so it implements I{1} by itself and has no base class. Name it for the interface that it hands on, or compose what it does into a class of its own.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private const string ENVELOPE = "Envelope";

    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        // While its author still types, the compiler takes an interface that nobody declares for the base class.
        if (symbol is { TypeKind: TypeKind.Class, IsAbstract: true, IsRecord: false, BaseType.TypeKind: not TypeKind.Error }
            && symbol.Name.EndsWith(ENVELOPE, StringComparison.Ordinal)
            && !HandsOnItsInterface(symbol)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    symbol.Name.Substring(0, symbol.Name.Length - ENVELOPE.Length)
                )
            );
    }

    /// <summary>Whether the class is the envelope of an interface and inherits no work of a base class.</summary>
    private static bool HandsOnItsInterface(INamedTypeSymbol symbol) =>
        symbol.BaseType is { SpecialType: SpecialType.System_Object }
        && symbol.Interfaces
            .Any(contract =>
                new IsEnvelopeOf(symbol, contract)
                    .Holds()
            );
}
