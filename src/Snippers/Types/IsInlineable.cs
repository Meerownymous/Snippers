using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Types;

/// <summary>Whether a method is private and a lambda could replace it, because the class names it only once.</summary>
public sealed class IsInlineable(IMethodSymbol method, Compilation compilation) : FactEnvelope(() =>
    method is { DeclaredAccessibility: Accessibility.Private, MethodKind: MethodKind.Ordinary, IsGenericMethod: false }
    && method.DeclaringSyntaxReferences
        .Select(declaration => declaration.GetSyntax())
        .All(CanBeLambda)
    && method.ContainingType
        .DeclaringSyntaxReferences
        .SelectMany(declaration =>
            declaration.GetSyntax()
                .DescendantNodes()
        ).OfType<IdentifierNameSyntax>()
        .Count(name => name.Identifier.ValueText == method.Name && RefersTo(name, method, compilation)) == 1
)
{
    private static bool RefersTo(IdentifierNameSyntax name, IMethodSymbol method, Compilation compilation) =>
        compilation.GetSemanticModel(name.SyntaxTree)
            .GetSymbolInfo(name) is var named
        && named.CandidateSymbols
            .Append(named.Symbol)
            .Any(symbol => SymbolEqualityComparer.Default.Equals(symbol?.OriginalDefinition, method.OriginalDefinition));

    private static bool CanBeLambda(SyntaxNode declaration) =>
        declaration is MethodDeclarationSyntax method
        && (method.Body is { } || method.ExpressionBody is { })
        && !method.DescendantNodes()
            .OfType<YieldStatementSyntax>()
            .Any();
}
