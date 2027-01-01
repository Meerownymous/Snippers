using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate;

/// <summary>Inspection of every symbol of the given kinds.</summary>
public sealed class SymbolInspection<TSymbol>(Action<SymbolAnalysisContext, TSymbol, DiagnosticDescriptor> report, params SymbolKind[] kinds)
    : InspectionEnvelope((analysis, finding) =>
        analysis.RegisterSymbolAction(
            // Roslyn passes each symbol as its base interface, and the kind tells us its actual class.
#pragma warning disable SNIP1021_Cast
            context => report(context, (TSymbol)context.Symbol, finding),
#pragma warning restore SNIP1021_Cast
            kinds
        )
    )
    where TSymbol : ISymbol;
