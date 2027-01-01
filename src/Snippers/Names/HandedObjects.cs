using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Names;

/// <summary>What an argument contains: the argument itself, its elements and generic arguments, or the result of a function without parameters.</summary>
public sealed class HandedObjects(ITypeSymbol argument) : IEnumerable<ITypeSymbol>
{
    public IEnumerator<ITypeSymbol> GetEnumerator() =>
        (
            argument switch
            {
                IArrayTypeSymbol array => new HandedObjects(array.ElementType),
                INamedTypeSymbol { DelegateInvokeMethod: { Parameters.IsEmpty: true } source } => new HandedObjects(source.ReturnType),
                INamedTypeSymbol { TypeKind: not TypeKind.Delegate } named =>
                    named.TypeArguments
                        .SelectMany(part => new HandedObjects(part))
                        .Prepend(named),
                _ => Enumerable.Empty<ITypeSymbol>()
            }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
