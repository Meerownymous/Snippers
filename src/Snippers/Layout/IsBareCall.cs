using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression is a call without arguments on a new object made without arguments.</summary>
public sealed class IsBareCall(ExpressionSyntax expression) : FactEnvelope(() =>
    expression is InvocationExpressionSyntax
    {
        ArgumentList.Arguments.Count: 0,
        Expression: MemberAccessExpressionSyntax
        {
            Expression: BaseObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0, Initializer: null }
        }
    }
);
