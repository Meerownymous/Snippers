using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>
/// How deep steps with arguments are nested: a lambda takes one level off its body, and creating an object from values
/// counts as a value.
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
    private static int DepthOfCall(ArgumentListSyntax list) =>
        list.Arguments.Count > 0
            ? 1 + list.Arguments.Max(argument =>
                new StepDepth(argument)
                    .Value()
            )
            : 0;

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
