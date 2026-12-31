using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression builds on another one before it, as a call builds on its receiver.</summary>
public sealed class IsLink(ExpressionSyntax expression) : FactEnvelope(() =>
    expression is InvocationExpressionSyntax call &&
    !new IsNameOf(call)
        .Holds() ||
    expression is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ConditionalAccessExpressionSyntax or
        MemberBindingExpressionSyntax or ElementBindingExpressionSyntax ||
    expression.IsKind(SyntaxKind.SuppressNullableWarningExpression)
);
