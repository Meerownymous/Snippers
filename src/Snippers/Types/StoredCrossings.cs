using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Each stored record that a caller of the interfaces can reach, such as "Page.Order: Order is stored".</summary>
public sealed class StoredCrossings(
    IEnumerable<INamedTypeSymbol> boundaries,
    Lazy<IReadOnlyDictionary<INamedTypeSymbol, string>> pathByStored,
    Func<INamedTypeSymbol, bool> isOfTheCode
) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReachedSymbols(
            boundaries.SelectMany(boundary => boundary.TypeArguments),
            reached =>
                isOfTheCode(reached) && !pathByStored.Value.ContainsKey(reached)
                    ? HandedOut(reached)
                    : Enumerable.Empty<(string, ITypeSymbol)>()
        ).Where(reached => pathByStored.Value.ContainsKey(reached.Symbol))
            .Select(reached =>
                $"{Place(reached.Path, reached.Symbol)}{reached.Symbol.Name} is stored{Origin(pathByStored.Value[reached.Symbol], reached.Symbol)}"
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static string Place(string path, INamedTypeSymbol symbol) =>
        path == symbol.Name ? string.Empty : $"{path}: ";

    private static string Origin(string path, INamedTypeSymbol symbol) =>
        path == symbol.Name ? string.Empty : $" as {path}";

    private static IEnumerable<(string Step, ITypeSymbol Next)> HandedOut(INamedTypeSymbol symbol) =>
        symbol.GetMembers()
            .Where(member =>
                !member.IsStatic
                && !new IsHidden(member)
                    .Holds()
            ).OrderBy(member => member.Kind == SymbolKind.Method)
            .SelectMany(member =>
                Answers(member)
                    .Select(answer => ($".{member.Name}", answer))
            ).Concat(
                symbol.AllInterfaces
                    .Prepend(symbol.BaseType)
                    .OfType<ITypeSymbol>()
                    .Select(parent => (string.Empty, parent))
            );

    private static IEnumerable<ITypeSymbol> Answers(ISymbol member) =>
        member switch
        {
            IFieldSymbol field => new[] { field.Type },
            IPropertySymbol property => new[] { property.Type },
            IEventSymbol happening => new[] { happening.Type },
            IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.DelegateInvoke } method =>
                method.Parameters
                    .Where(parameter => parameter.RefKind == RefKind.Out)
                    .Select(parameter => parameter.Type)
                    .Prepend(method.ReturnType),
            _ => Enumerable.Empty<ITypeSymbol>()
        };
}
