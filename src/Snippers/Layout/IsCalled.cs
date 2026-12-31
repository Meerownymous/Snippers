using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the surrounding expression calls this one.</summary>
public sealed class IsCalled(ExpressionSyntax expression) : FactEnvelope(() =>
    expression.Parent is InvocationExpressionSyntax call && call.Expression == expression
);
