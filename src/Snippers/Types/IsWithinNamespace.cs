using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the symbol is in one of the namespaces or in a namespace below them.</summary>
public sealed class IsWithinNamespace(ISymbol symbol, IEnumerable<string> namespaces) : FactEnvelope(() =>
    namespaces.Any(space =>
        $"{symbol.ContainingNamespace.ToDisplayString()}."
            .StartsWith($"{space}.", StringComparison.Ordinal)
    )
);
