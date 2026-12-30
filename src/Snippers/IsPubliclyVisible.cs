using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether the symbol and everything around it are public.</summary>
public sealed class IsPubliclyVisible(ISymbol symbol) : FactEnvelope(() =>
    symbol.DeclaredAccessibility == Accessibility.Public &&
    (symbol.ContainingType is not { } surrounding ||
    new IsPubliclyVisible(surrounding)
        .Holds()
    )
);
