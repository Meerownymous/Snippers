using System;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the class is static and named like `Assert` of xunit, in a project that references xunit.</summary>
public sealed class IsAssertClass(INamedTypeSymbol symbol, Compilation compilation) : FactEnvelope(() =>
    symbol is { TypeKind: TypeKind.Class, IsStatic: true } &&
    symbol.Name.StartsWith(PREFIX, StringComparison.Ordinal) &&
    (symbol.Name.Length == PREFIX.Length || char.IsUpper(symbol.Name[PREFIX.Length])) &&
    !compilation.GetTypesByMetadataName("Xunit.Assert").IsEmpty
)
{
    private const string PREFIX = "Assert";
}
