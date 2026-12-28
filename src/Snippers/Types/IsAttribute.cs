using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the class is an attribute.</summary>
public sealed class IsAttribute(INamedTypeSymbol symbol) : FactEnvelope(() =>
    new Lineage(symbol)
        .Any(ancestor => ancestor.ToDisplayString() == "System.Attribute")
);
