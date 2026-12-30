using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the symbol is a C# 14 `extension(…)` block.</summary>
public sealed class IsExtensionBlock(ISymbol symbol) : FactEnvelope(
    () => symbol is INamedTypeSymbol { TypeKind: EXTENSION_BLOCK }
)
{
    private const TypeKind EXTENSION_BLOCK =
        (TypeKind)14;
}
