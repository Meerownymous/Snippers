using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>What happens when a piece of code is evaluated.</summary>
public static class EvaluationSmarts
{
    /// <summary>Node and everything inside it, except the bodies of nested callables.</summary>
    public static IEnumerable<SyntaxNode> Evaluated(this SyntaxNode node) => new EvaluatedNodes(node);
}
