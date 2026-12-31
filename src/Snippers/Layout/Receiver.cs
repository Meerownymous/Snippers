using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Expression that a link builds on.</summary>
public sealed class Receiver(ExpressionSyntax link) : ScalarEnvelope<ExpressionSyntax>(() =>
    link switch
    {
        InvocationExpressionSyntax call => call.Expression,
        MemberAccessExpressionSyntax access => access.Expression,
        ElementAccessExpressionSyntax element => element.Expression,
        ConditionalAccessExpressionSyntax access => access.WhenNotNull,
        PostfixUnaryExpressionSyntax postfix => postfix.Operand,
        _ => new BoundAccess(link)
            .Value().Expression
    }
);
