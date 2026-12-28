using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the node gives the same value at any time and changes nothing.</summary>
public sealed class IsPure(SyntaxNode node, SemanticModel model, ImmutableHashSet<ISymbol> openMethods) : FactEnvelope(() =>
    !new Assigns(node)
        .Holds() &&
    !new ReadsState(node, model)
        .Holds() &&
    node.Evaluated()
        .All(part => IsPurePart(part, model, openMethods))
)
{
    /// <summary>Purity of a node outside every method that is asked about.</summary>
    public IsPure(SyntaxNode node, SemanticModel model)
        : this(
            node,
            model,
            ImmutableHashSet.Create<ISymbol>(SymbolEqualityComparer.Default)
        )
    {
    }

    private static bool IsPurePart(SyntaxNode part, SemanticModel model, ImmutableHashSet<ISymbol> openMethods) =>
        part switch
        {
            InvocationExpressionSyntax call => IsPureCall(call, model, openMethods),
            BaseObjectCreationExpressionSyntax or AwaitExpressionSyntax => false,
            CommonForEachStatementSyntax or YieldStatementSyntax or ThrowExpressionSyntax or ThrowStatementSyntax => false,
            _ => true
        };

    private static bool IsPureCall(InvocationExpressionSyntax call, SemanticModel model, ImmutableHashSet<ISymbol> openMethods) =>
        model.GetSymbolInfo(call).Symbol is IMethodSymbol { IsAbstract: false, IsVirtual: false, IsOverride: false } method &&
        !openMethods.Contains(method.OriginalDefinition) &&
        method.OriginalDefinition.DeclaringSyntaxReferences
            .Where(reference => reference.SyntaxTree == model.SyntaxTree)
            .SelectMany(reference => Bodies(reference.GetSyntax()))
            .ToList() is { Count: 1 } bodies &&
        new IsPure(
            bodies[0],
            model,
            openMethods.Add(method.OriginalDefinition)
        ).Holds();

    private static SyntaxNode[] Bodies(SyntaxNode declaration) =>
        declaration switch
        {
            BaseMethodDeclarationSyntax { ExpressionBody: { } body } => [body],
            BaseMethodDeclarationSyntax { Body: { } body } => [body],
            LocalFunctionStatementSyntax { ExpressionBody: { } body } => [body],
            LocalFunctionStatementSyntax { Body: { } body } => [body],
            _ => []
        };
}
