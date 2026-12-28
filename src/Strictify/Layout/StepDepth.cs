using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>
/// How deep steps with arguments lie inside each other: a lambda takes one level off its body, and a construction of
/// values is a value.
/// </summary>
public sealed class StepDepth(SyntaxNode node) : ScalarEnvelope<int>(() =>
    node switch
    {
        InterpolatedStringExpressionSyntax => 0,
        AnonymousFunctionExpressionSyntax function => Math.Max(
            0,
            DepthWithin(function) - 1
        ),
        ImplicitObjectCreationExpressionSyntax creation => DepthWithin(creation),
        ObjectCreationExpressionSyntax creation => Math.Max(
            creation.ArgumentList is { } arguments ? DepthOfConstruction(arguments) : 0,
            creation.Initializer is { } initializer ? DepthWithin(initializer) : 0
        ),
        InvocationExpressionSyntax call when new IsNameOf(call)
            .Holds() => 0,
        InvocationExpressionSyntax call => new[]
        {
            DepthOfCall(call.ArgumentList),
            new StepDepth(call.Expression)
                .Value(),
            Math.Min(
                1,
                new Steps(call)
                    .Value() - 1
            )
        }.Max(),
        _ => DepthWithin(node)
    }
)
{
    /// <summary>The depth of a step with these arguments: none where it takes none.</summary>
    private static int DepthOfCall(ArgumentListSyntax list) =>
        list.Arguments.Count > 0
            ? 1 + list.Arguments.Max(argument =>
                new StepDepth(argument)
                    .Value()
            )
            : 0;

    /// <summary>The depth of a construction with these arguments: none where they are values that hold no such construction.</summary>
    private static int DepthOfConstruction(ArgumentListSyntax list) =>
        list.Arguments.Any(argument =>
            new StepDepth(argument)
                .Value() > 0 || HoldsConstruction(argument)
        )
                ? DepthOfCall(list)
                : 0;

    private static bool HoldsConstruction(ArgumentSyntax argument) =>
        argument.DescendantNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Any(creation => creation.ArgumentList is { Arguments.Count: > 0 });

    private static int DepthWithin(SyntaxNode node) =>
        node.ChildNodes()
            .Select(child =>
                new StepDepth(child)
                    .Value()
            ).DefaultIfEmpty(0)
            .Max();
}
