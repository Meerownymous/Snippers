using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression is one value or one comparison, not several joined by a sign such as "&amp;&amp;".</summary>
public sealed class IsOneValue(ExpressionSyntax expression) : FactEnvelope(() =>
    expression switch
    {
        ParenthesizedExpressionSyntax group => Holds(group.Expression),
        PrefixUnaryExpressionSyntax unary => Holds(unary.Operand),
        AwaitExpressionSyntax wait => Holds(wait.Expression),
        CastExpressionSyntax cast => Holds(cast.Expression),
        BinaryExpressionSyntax both => !IsJoin(both) &&
            !BeginsLine(both.OperatorToken) &&
            !BeginsLine(both.Right.GetFirstToken()) &&
            Holds(both.Left) &&
            Holds(both.Right),
        IsPatternExpressionSyntax question => !BeginsLine(question.IsKeyword) &&
            !SpansLines(question.Pattern) &&
            Holds(question.Expression),
        ConditionalExpressionSyntax or SwitchExpressionSyntax or AssignmentExpressionSyntax => false,
        _ => true
    }
)
{
    private static bool Holds(ExpressionSyntax part) =>
        new IsOneValue(part)
            .Holds();

    private static bool IsJoin(BinaryExpressionSyntax both) =>
        both.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression;

    private static bool BeginsLine(SyntaxToken token) =>
        new BeginsLine(token)
            .Holds();

    private static bool SpansLines(PatternSyntax pattern) =>
        new LineNumber(pattern.GetFirstToken())
            .Value() < new LineNumber(pattern.GetLastToken())
                .Value();
}
