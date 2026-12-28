using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>The members that a member overrides, implements or completes.</summary>
public sealed class OriginalMembers(ISymbol member) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        StatedOriginals(member)
            .Concat(
                ImplicitOriginals(member)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<ISymbol> StatedOriginals(ISymbol member) =>
        member switch
        {
            IMethodSymbol method => method.ExplicitInterfaceImplementations
                .Concat(
                    new[] { method.OverriddenMethod, method.PartialDefinitionPart }
                        .OfType<ISymbol>()
                ),
            IPropertySymbol property => property.ExplicitInterfaceImplementations
                .Concat(
                    new[] { property.OverriddenProperty }
                        .OfType<ISymbol>()
                ),
            IEventSymbol happening => happening.ExplicitInterfaceImplementations
                .Concat(
                    new[] { happening.OverriddenEvent }
                        .OfType<ISymbol>()
                ),
            _ => Enumerable.Empty<ISymbol>()
        };

    private static IEnumerable<ISymbol> ImplicitOriginals(ISymbol member) =>
        member.ContainingType is { } symbol
            ? symbol.AllInterfaces
                .SelectMany(contract => contract.GetMembers(member.Name))
                .Where(declared =>
                    SymbolEqualityComparer.Default.Equals(
                        symbol.FindImplementationForInterfaceMember(declared),
                        member
                    )
                )
            : Enumerable.Empty<ISymbol>();
}
