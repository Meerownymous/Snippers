using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression is a value written out in the code, such as a literal, a typeof or a nameof.</summary>
public sealed class IsSpelledOut(ExpressionSyntax expression) : FactEnvelope(() =>
    expression is LiteralExpressionSyntax or InterpolatedStringExpressionSyntax or TypeOfExpressionSyntax or
        SizeOfExpressionSyntax or DefaultExpressionSyntax ||
    expression is InvocationExpressionSyntax call &&
    new IsNameOf(call)
        .Holds() ||
    expression is ParenthesizedExpressionSyntax &&
    new StepDepth(expression)
        .Value() == 0 && new Steps(expression)
            .Value() == 0
);
