using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>The nested input and the nested result with which a class fills its boundaries, one each at most.</summary>
public sealed class NestedContracts(INamedTypeSymbol symbol, IEnumerable<INamedTypeSymbol> boundaries) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        First(boundary => new BoundaryInputs(boundary))
            .Concat(
                First(boundary => new BoundaryResults(boundary))
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<INamedTypeSymbol> First(Func<INamedTypeSymbol, IEnumerable<ITypeSymbol>> boundaryAsArguments) =>
        boundaries.SelectMany(boundaryAsArguments)
            .SelectMany(argument => new NamedParts(argument))
            .Select(part => part.OriginalDefinition)
            .Where(part =>
                part.TypeKind != TypeKind.Enum
                && SymbolEqualityComparer.Default.Equals(part.ContainingType, symbol)
            ).Take(1);
}
