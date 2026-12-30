using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Flow;

/// <summary>Whether the node always gives the same value and changes nothing.</summary>
public sealed class IsPure(SyntaxNode node, SemanticModel model, AnalyzerOptions options, ImmutableHashSet<ISymbol> openMethods) : FactEnvelope(() =>
    !new Assigns(node)
        .Holds() &&
    !new ReadsState(node, model)
        .Holds() &&
    node.Evaluated()
        .All(part => IsPurePart(part, model, options, openMethods))
)
{
    /// <summary>Purity of a node that isn't inside a method already being checked.</summary>
    public IsPure(SyntaxNode node, SemanticModel model, AnalyzerOptions options)
        : this(
            node,
            model,
            options,
            ImmutableHashSet.Create<ISymbol>(SymbolEqualityComparer.Default)
        )
    {
    }

    private static bool IsPurePart(SyntaxNode part, SemanticModel model, AnalyzerOptions options, ImmutableHashSet<ISymbol> openMethods) =>
        part switch
        {
            InvocationExpressionSyntax call => IsPureCall(call, model, options, openMethods),
            BaseObjectCreationExpressionSyntax creation => IsPureCreation(creation, model, options),
            AwaitExpressionSyntax => false,
            CommonForEachStatementSyntax or YieldStatementSyntax or ThrowExpressionSyntax or ThrowStatementSyntax => false,
            _ => true
        };

    private static bool IsPureCall(InvocationExpressionSyntax call, SemanticModel model, AnalyzerOptions options, ImmutableHashSet<ISymbol> openMethods) =>
        model.GetSymbolInfo(call).Symbol is IMethodSymbol { IsAbstract: false, IsVirtual: false, IsOverride: false } method &&
        !openMethods.Contains(method.OriginalDefinition) &&
        method.OriginalDefinition.DeclaringSyntaxReferences
            .Where(reference => reference.SyntaxTree == model.SyntaxTree)
            .SelectMany(reference => Bodies(reference.GetSyntax()))
            .ToList() is { Count: 1 } bodies &&
        new IsPure(
            bodies[0],
            model,
            options,
            openMethods.Add(method.OriginalDefinition)
        ).Holds();

    private static bool IsPureCreation(BaseObjectCreationExpressionSyntax creation, SemanticModel model, AnalyzerOptions options) =>
        model.GetTypeInfo(creation).Type is INamedTypeSymbol { ContainingAssembly: { } assembly } created &&
        (
            new IsOfTheCode(assembly, model.Compilation, options)
                .Holds() ||
            creation.ArgumentList is not { Arguments.Count: > 0 } &&
            created.ContainingNamespace.ToDisplayString() is "System.Collections.Generic"
        );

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
