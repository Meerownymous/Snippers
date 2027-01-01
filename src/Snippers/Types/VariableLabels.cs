using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Label for each variable among the given symbols, independent of its name.</summary>
public sealed class VariableLabels(IEnumerable<ISymbol> symbols) : IEnumerable<KeyValuePair<ISymbol, string>>
{
    public IEnumerator<KeyValuePair<ISymbol, string>> GetEnumerator()
    {
        var used = symbols
            .Distinct(SymbolEqualityComparer.Default)
            .OfType<ISymbol>()
            .ToImmutableArray();
        foreach (var labelled in LocalLabels(used))
            yield return labelled;
        foreach (var labelled in ParameterLabels(used))
            yield return labelled;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<KeyValuePair<ISymbol, string>> LocalLabels(IEnumerable<ISymbol> used) =>
        used.Where(IsLocal)
            .Select((local, order) => new KeyValuePair<ISymbol, string>(local, $"local#{order}"));

    private static IEnumerable<KeyValuePair<ISymbol, string>> ParameterLabels(IEnumerable<ISymbol> used) =>
        used.Where(symbol => !IsLocal(symbol))
            .OfType<IParameterSymbol>()
            .OrderBy(parameter => parameter.Ordinal)
            .GroupBy(parameter => $"{Owner(parameter)} {parameter.RefKind} {new SymbolText(parameter.Type).Value()}")
            .SelectMany(twins =>
                twins.Select((parameter, order) =>
                    new KeyValuePair<ISymbol, string>(parameter, $"{twins.Key}#{order}")
                )
            );

    private static string Owner(IParameterSymbol parameter) =>
        parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor } ? "class" : "method";

    private static bool IsLocal(ISymbol symbol) =>
        new IsLocalSymbol(symbol)
            .Holds();
}
