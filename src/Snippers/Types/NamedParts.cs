using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>The symbol with its elements and generic arguments: <c>Task</c> and <c>Post</c> for <c>Task&lt;Post[]&gt;</c>.</summary>
public sealed class NamedParts(ITypeSymbol symbol) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        (
            symbol switch
            {
                IArrayTypeSymbol array => new NamedParts(array.ElementType),
                INamedTypeSymbol { TypeKind: not TypeKind.Error } named =>
                    named.TypeArguments
                        .SelectMany(argument => new NamedParts(argument))
                        .Prepend(named),
                _ => Enumerable.Empty<INamedTypeSymbol>()
            }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
