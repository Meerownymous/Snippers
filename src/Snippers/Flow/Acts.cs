using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the node calls, constructs, awaits or assigns something.</summary>
public sealed class Acts(SyntaxNode node) : FactEnvelope(() =>
    node.Evaluated()
        .Any(part => part is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or AwaitExpressionSyntax)
    || new Assigns(node)
        .Holds()
);
