using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ConditionParts = (Microsoft.CodeAnalysis.SyntaxToken Opening, Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax Value, Microsoft.CodeAnalysis.SyntaxToken Closing);

namespace Snippers.Layout;

/// <summary>Condition of an if or a while with its parentheses, or none if it has several parts one below the other.</summary>
public sealed class OneCondition(SyntaxNode statement) : IEnumerable<ConditionParts>
{
    public IEnumerator<ConditionParts> GetEnumerator() =>
        Parts()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ConditionParts> Parts() =>
        statement switch
        {
            IfStatementSyntax choice when IsOne(choice.Condition) =>
                [(choice.OpenParenToken, choice.Condition, choice.CloseParenToken)],
            WhileStatementSyntax loop when IsOne(loop.Condition) =>
                [(loop.OpenParenToken, loop.Condition, loop.CloseParenToken)],
            DoStatementSyntax loop when IsOne(loop.Condition) =>
                [(loop.OpenParenToken, loop.Condition, loop.CloseParenToken)],
            _ => []
        };

    private static bool IsOne(ExpressionSyntax condition) =>
        new IsOneValue(condition)
            .Holds();
}
