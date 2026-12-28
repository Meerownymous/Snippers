using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>What happens when a piece of code is evaluated.</summary>
public static class EvaluationSmarts
{
    /// <summary>The node and all it holds, the bodies of nested callables left out.</summary>
    public static IEnumerable<SyntaxNode> Evaluated(this SyntaxNode node) => new EvaluatedNodes(node);
}
