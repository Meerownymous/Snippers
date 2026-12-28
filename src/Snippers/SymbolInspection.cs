using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers;

/// <summary>An inspection of each symbol of the given kinds.</summary>
public sealed class SymbolInspection<TSymbol>(Action<SymbolAnalysisContext, TSymbol, DiagnosticDescriptor> report, params SymbolKind[] kinds) : IInspection
    where TSymbol : ISymbol
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterSymbolAction(
            // Roslyn hands over each symbol as its base interface, and the kind tells its class.
#pragma warning disable SNIP1021_Cast
            context => report(context, (TSymbol)context.Symbol, finding),
#pragma warning restore SNIP1021_Cast
            kinds
        );
}
