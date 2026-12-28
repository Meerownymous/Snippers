using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the class is an attribute.</summary>
public sealed class IsAttribute(INamedTypeSymbol symbol) : FactEnvelope(() =>
    // The language makes an attribute of one base class alone.
    new Lineage(symbol)
        .Any(ancestor => ancestor.ToDisplayString() == "System.Attribute")
);
