using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the class is one of the two unions of the package OneOf, of any number of cases.</summary>
public sealed class IsUnion(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.Name is "OneOf" or "OneOfBase" && symbol.ContainingNamespace.ToDisplayString() == "OneOf"
);
