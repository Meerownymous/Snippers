using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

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
