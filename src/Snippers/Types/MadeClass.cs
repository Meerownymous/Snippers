using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Class of the new object that an extension method returns or passes on, or none if it does anything else.</summary>
public sealed class MadeClass(IBlockOperation body, string methodName) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        body.Operations
            .Take(body.Operations.Length == 1 ? 1 : 0)
            .OfType<IReturnOperation>()
            .SelectMany(result => result.ReturnedValue is { } returned ? Creations(returned) : [])
            .Select(creation => creation.Type)
            .OfType<INamedTypeSymbol>()
            .Select(made => made.OriginalDefinition)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<IObjectCreationOperation> Creations(IOperation returned)
    {
        var value = new Unconverted(returned)
            .Value();
        return new IsHandover(value, methodName)
            .Holds()
                ? value.ChildOperations
                    .OfType<IArgumentOperation>()
                    .Select(handed =>
                        new Unconverted(handed.Value)
                            .Value()
                    ).OfType<IObjectCreationOperation>()
                : new[] { value }
                    .OfType<IObjectCreationOperation>();
    }
}
