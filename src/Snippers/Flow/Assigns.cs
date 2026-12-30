using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the node assigns a variable or a member anywhere inside it.</summary>
public sealed class Assigns(SyntaxNode node) : FactEnvelope(() =>
    node.Evaluated()
        .Any(IsAssigning)
)
{
    private static bool IsAssigning(SyntaxNode node) =>
        node is AssignmentExpressionSyntax ||
        node is ArgumentListSyntax list && list.Arguments.Any(PassesByReference) ||
        node.IsKind(SyntaxKind.PreIncrementExpression) ||
        node.IsKind(SyntaxKind.PreDecrementExpression) ||
        node.IsKind(SyntaxKind.PostIncrementExpression) ||
        node.IsKind(SyntaxKind.PostDecrementExpression);

    private static bool PassesByReference(ArgumentSyntax argument) =>
        argument.RefKindKeyword.Kind() is SyntaxKind.RefKeyword or SyntaxKind.OutKeyword &&
        argument.Expression is not DeclarationExpressionSyntax;
}
