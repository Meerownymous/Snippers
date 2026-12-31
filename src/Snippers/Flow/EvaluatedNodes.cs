using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Node and everything inside it, except the bodies of nested callables.</summary>
public sealed class EvaluatedNodes(SyntaxNode node) : IEnumerable<SyntaxNode>
{
    public IEnumerator<SyntaxNode> GetEnumerator() =>
        node.DescendantNodesAndSelf(part =>
            !new IsNestedCallable(part)
                .Holds()
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>What happens when a piece of code is evaluated.</summary>
public static partial class EvaluationSmarts
{
    /// <summary>Node and everything inside it, except the bodies of nested callables.</summary>
    public static IEnumerable<SyntaxNode> Evaluated(this SyntaxNode node) => new EvaluatedNodes(node);
}
