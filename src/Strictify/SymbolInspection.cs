using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>An inspection of each symbol of the given kinds.</summary>
public sealed class SymbolInspection<TSymbol>(Action<SymbolAnalysisContext, TSymbol, DiagnosticDescriptor> report, params SymbolKind[] kinds) : IInspection
    where TSymbol : ISymbol
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterSymbolAction(
            // Roslyn hands over each symbol as its base interface, and the kind tells its class.
#pragma warning disable STRICT1021
            context => report(context, (TSymbol)context.Symbol, finding),
#pragma warning restore STRICT1021
            kinds
        );
}
