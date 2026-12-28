using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether a symbol is a block `extension(…)` of C# 14.</summary>
public sealed class IsExtensionBlock(ISymbol symbol) : FactEnvelope(
    () => symbol is INamedTypeSymbol { TypeKind: EXTENSION_BLOCK }
)
{
    private const TypeKind EXTENSION_BLOCK =
        // The compiler of these rules does not name that kind yet.
        (TypeKind)14;
}
