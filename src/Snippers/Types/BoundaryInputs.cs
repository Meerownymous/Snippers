using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>What a boundary takes: every argument but the last, and the last one too if it is declared with <c>in</c>.</summary>
public sealed class BoundaryInputs(INamedTypeSymbol boundary) : IEnumerable<ITypeSymbol>
{
    public IEnumerator<ITypeSymbol> GetEnumerator() =>
        boundary.TypeArguments
            .Where((_, position) =>
                position < boundary.Arity - 1
                || boundary.TypeParameters[position].Variance == VarianceKind.In
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
