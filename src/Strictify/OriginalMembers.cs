using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>The members that a member overrides, implements or completes.</summary>
public sealed class OriginalMembers(ISymbol member) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        StatedOriginals(member)
            .Concat(
                ImplicitOriginals(member)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// The members that the declaration of the member states: the one it overrides, those it implements explicitly, and the
    /// partial definition it completes.
    /// </summary>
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

    /// <summary>The interface members that the member implements under their own name, without stating them.</summary>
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
