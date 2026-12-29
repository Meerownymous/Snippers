using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the parameter is the object that an extension method extends.</summary>
public sealed class IsExtendedParameter(IParameterSymbol parameter) : FactEnvelope(
    () => parameter.Ordinal == 0 && OpensExtension(parameter.ContainingSymbol)
)
{
    private static bool OpensExtension(ISymbol holder) =>
        holder is IMethodSymbol { IsExtensionMethod: true } ||
        new IsExtensionBlock(holder)
            .Holds();
}
