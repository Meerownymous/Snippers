using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the node has at most one step with arguments, and each argument of it is a value.</summary>
public sealed class IsOneStep(SyntaxNode node) : FactEnvelope(() => Weight(node) < 2)
{
    private static int Weight(SyntaxNode part) =>
        new StepDepth(part)
            .Value() is var depth && depth > 0
                ? part switch
                {
                    BaseObjectCreationExpressionSyntax { Initializer: null } => depth,
                    InvocationExpressionSyntax call when IsOnAValue(call) => depth,
                    BaseObjectCreationExpressionSyntax or InvocationExpressionSyntax => 2,
                    _ => part.ChildNodes()
                        .Sum(Weight)
                }
                : 0;

    private static bool IsOnAValue(InvocationExpressionSyntax call) =>
        new Steps(call)
            .Value() == 1 &&
        new StepDepth(call.Expression)
            .Value() == 0;
}
