using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Names;

/// <summary>Members of an object, including those from its base classes and interfaces.</summary>
public sealed class ObjectMembers(ITypeSymbol symbol) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        new[] { symbol }
            .OfType<INamedTypeSymbol>()
            .SelectMany(named => new Lineage(named))
            .Concat(symbol.AllInterfaces)
            .SelectMany(source => source.GetMembers())
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
