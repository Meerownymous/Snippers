using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the property always keeps the value its object was created with.</summary>
public sealed class IsImmutable(IPropertySymbol property) : FactEnvelope(() =>
    property is { IsAbstract: false, IsVirtual: false, IsOverride: false } &&
    (
        property is { SetMethod.IsInitOnly: true } ||
        property is { SetMethod: null } && property.DeclaringSyntaxReferences.Any(part => IsStored(part.GetSyntax()))
    )
)
{
    private static bool IsStored(SyntaxNode declaration) =>
        declaration is ParameterSyntax ||
        declaration is PropertyDeclarationSyntax { AccessorList: { } accessors } &&
        accessors.Accessors.All(accessor => accessor.Body is null && accessor.ExpressionBody is null);
}
