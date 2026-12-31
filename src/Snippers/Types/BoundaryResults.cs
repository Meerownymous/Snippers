using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>What a boundary returns: its last argument, or the first case of a union, because the others are refusals.</summary>
public sealed class BoundaryResults(INamedTypeSymbol boundary) : IEnumerable<ITypeSymbol>
{
    public IEnumerator<ITypeSymbol> GetEnumerator() =>
        boundary.TypeArguments
            .Skip(boundary.Arity - 1)
            .Where(_ => boundary.TypeParameters.Last().Variance != VarianceKind.In)
            .Select(Success)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static ITypeSymbol Success(ITypeSymbol result) =>
        result is INamedTypeSymbol { IsGenericType: true } named && IsPassing(named)
            ? Success(named.TypeArguments[0])
            : result;

    private static bool IsPassing(INamedTypeSymbol named) =>
        named.Name is "Task" or "ValueTask" && named.ContainingNamespace.ToDisplayString() == "System.Threading.Tasks"
        || new IsUnion(named)
            .Holds();
}
