using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Names;

/// <summary>Whether the token begins a class, an interface member, an extension method or an additional constructor.</summary>
public sealed class HasCommentPlace(SyntaxToken token) : FactEnvelope(() =>
    token.Parent is { } node &&
    node.AncestorsAndSelf()
        .OfType<MemberDeclarationSyntax>()
        .Any(declaration => declaration.GetFirstToken() == token && IsPlace(declaration))
)
{
    private static bool IsPlace(MemberDeclarationSyntax declaration) =>
        declaration switch
        {
            BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or EnumMemberDeclarationSyntax => true,
            ConstructorDeclarationSyntax constructor => IsFurther(constructor),
            PropertyDeclarationSyntax { Parent: RecordDeclarationSyntax } => true,
            MethodDeclarationSyntax { Parent: ClassDeclarationSyntax } method => IsExtension(method),
            _ => declaration.Parent is not (ClassDeclarationSyntax or StructDeclarationSyntax or RecordDeclarationSyntax)
        };

    private static bool IsFurther(ConstructorDeclarationSyntax constructor) =>
        constructor.Parent is TypeDeclarationSyntax owner &&
        (
            owner.ParameterList is { } ||
            owner.Modifiers.Any(SyntaxKind.PartialKeyword) ||
            owner.Members
                .OfType<ConstructorDeclarationSyntax>()
                .Count(other => !other.Modifiers.Any(SyntaxKind.StaticKeyword)) > 1
        );

    private static bool IsExtension(MethodDeclarationSyntax method) =>
        method.ParameterList.Parameters
            .Take(1)
            .Any(parameter => parameter.Modifiers.Any(SyntaxKind.ThisKeyword));
}
