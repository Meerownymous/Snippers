using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether a symbol is a block `extension(…)` of C# 14.</summary>
public sealed class IsExtensionBlock(ISymbol symbol) : FactEnvelope(
    () => symbol is INamedTypeSymbol { TypeKind: EXTENSION_BLOCK }
)
{
    private const TypeKind EXTENSION_BLOCK =
        (TypeKind)14;
}
