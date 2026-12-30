using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether there is an await anywhere inside the node.</summary>
public sealed class Awaits(SyntaxNode node) : FactEnvelope(() =>
    node.DescendantNodesAndSelf()
        .Any(part => part is AwaitExpressionSyntax)
);
