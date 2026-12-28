using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether a generic class takes, holds and gives no value of its parameter.</summary>
public sealed class IsWithoutValue(ITypeParameterSymbol parameter, INamedTypeSymbol owner) : FactEnvelope(() =>
    !IsConstrained(parameter) &&
    !owner.GetMembers()
        .SelectMany(SignatureSymbols)
        .Concat(owner.AllInterfaces)
        .Concat(
            BaseSymbols(owner)
        ).Any(symbol => Mentions(symbol, parameter, owner))
)
{
    // A constraint says what the type parameter is made or used for.
    private static bool IsConstrained(ITypeParameterSymbol parameter) =>
        parameter.HasConstructorConstraint || parameter.ConstraintTypes.Length > 0;

    private static IEnumerable<ITypeSymbol> BaseSymbols(INamedTypeSymbol owner) =>
        owner.BaseType is { } parent
            ? new ITypeSymbol[] { parent }
            : Enumerable.Empty<ITypeSymbol>();

    private static IEnumerable<ITypeSymbol> SignatureSymbols(ISymbol member) =>
        member switch
        {
            IFieldSymbol field => new[] { field.Type },
            IPropertySymbol property => property.Parameters
                .Select(given => given.Type)
                .Append(property.Type),
            IEventSymbol raised => new[] { raised.Type },
            IMethodSymbol method => method.Parameters
                .Select(given => given.Type)
                .Append(method.ReturnType),
            _ => Enumerable.Empty<ITypeSymbol>()
        };

    /// <summary>Whether the symbol holds the parameter, less where the owner names itself, as a record does in its Equals.</summary>
    private static bool Mentions(ITypeSymbol symbol, ITypeParameterSymbol parameter, INamedTypeSymbol owner) =>
        symbol switch
        {
            ITypeParameterSymbol other => SymbolEqualityComparer.Default.Equals(other, parameter),
            IArrayTypeSymbol array => Mentions(array.ElementType, parameter, owner),
            IPointerTypeSymbol pointer => Mentions(pointer.PointedAtType, parameter, owner),
            INamedTypeSymbol named => !SymbolEqualityComparer.Default.Equals(named.OriginalDefinition, owner) &&
                named.TypeArguments
                    .Any(argument => Mentions(argument, parameter, owner)),
            _ => false
        };
}
