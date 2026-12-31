using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Generic interfaces of a symbol that the .editorconfig lists as boundaries, with their arguments.</summary>
public sealed class ListedBoundaries(INamedTypeSymbol symbol, Location place, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator()
    {
        var names = new ListedNames(options, place, "snippers.boundary_interfaces")
            .ToArray();
        return (
            names.Length == 0
                ? Enumerable.Empty<INamedTypeSymbol>()
                : symbol.AllInterfaces
                    .Prepend(symbol)
                    .Where(contract => contract is { TypeKind: TypeKind.Interface, IsGenericType: true } && names.Contains(contract.Name))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
