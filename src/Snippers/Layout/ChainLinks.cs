using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ChainLink = (Microsoft.CodeAnalysis.SyntaxToken Sign, Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax Start, bool IsLaterCall);

namespace Snippers.Layout;

/// <summary>
/// Each "." or "?." of the chain that ends in this expression, from its start on: none where the expression is part of a
/// longer chain.
/// </summary>
public sealed class ChainLinks(ExpressionSyntax end) : IEnumerable<ChainLink>
{
    public IEnumerator<ChainLink> GetEnumerator() =>
        Links()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ChainLink> Links() =>
        new IsLink(end)
            .Holds() &&
        !IsPart(end)
                ? LinksBetween(
                    PartsFromStart(end)
                        .Reverse()
                        .ToList()
                )
                : [];

    private static IEnumerable<ChainLink> LinksBetween(IReadOnlyList<ExpressionSyntax> parts)
    {
        var called = !NamesWithoutCall(parts[0]) &&
        !new IsSpelledOut(parts[0])
            .Holds();
        foreach (var part in parts)
            foreach (var sign in LeadingSigns(part))
            {
                yield return (sign, parts[0], called &&
                new IsCalled(part)
                    .Holds()
                );
                called |= new IsCalled(part)
                    .Holds();
            }
    }

    private static IEnumerable<SyntaxToken> LeadingSigns(ExpressionSyntax part) =>
        part switch
        {
            MemberAccessExpressionSyntax access => [access.OperatorToken],
            MemberBindingExpressionSyntax or ElementBindingExpressionSyntax => [
                new BoundAccess(part)
                    .Value().OperatorToken],
            _ => []
        };

    private static IEnumerable<ExpressionSyntax> PartsFromStart(ExpressionSyntax part)
    {
        for (; new IsLink(part)
            .Holds(); part = new Receiver(part)
                .Value()
        )
            yield return part;
        yield return part;
    }

    private static bool IsPart(ExpressionSyntax part) =>
        part.Parent is ConditionalAccessExpressionSyntax ||
        part.Parent is ExpressionSyntax whole &&
        new IsLink(whole)
            .Holds() &&
        new Receiver(whole)
            .Value() == part;

    private static bool NamesWithoutCall(ExpressionSyntax start) =>
        start is SimpleNameSyntax or InstanceExpressionSyntax or PredefinedTypeSyntax or AliasQualifiedNameSyntax &&
        !new IsCalled(start)
            .Holds();
}
