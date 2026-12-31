using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Names;

/// <summary>Whether the name comes from another declaration, such as a base class, an interface or the first half of a partial method.</summary>
public sealed class IsImposed(ISymbol symbol) : FactEnvelope(() =>
    symbol switch
    {
        IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { IsRecord: true } record } } value =>
            IsImposedOnRecord(record, value.Name),
        IParameterSymbol parameter => new OriginalMembers(parameter.ContainingSymbol)
            .SelectMany(Parameters)
            .Any(original => original.Ordinal == parameter.Ordinal && original.Name == parameter.Name),
        _ => new OriginalMembers(symbol)
            .Any()
    }
)
{
    private static bool IsImposedOnRecord(INamedTypeSymbol record, string name) =>
        record.GetMembers(name)
            .Any(member =>
                new OriginalMembers(member)
                    .Any()
            )
        || new Lineage(record)
            .Skip(1)
            .SelectMany(ancestor => ancestor.GetMembers(name))
            .Any();

    private static IEnumerable<IParameterSymbol> Parameters(ISymbol member) =>
        member switch
        {
            IMethodSymbol method => method.Parameters,
            IPropertySymbol property => property.Parameters,
            _ => Enumerable.Empty<IParameterSymbol>()
        };
}
