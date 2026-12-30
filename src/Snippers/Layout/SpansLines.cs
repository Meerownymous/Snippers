using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression ends on a different line than it begins.</summary>
public sealed class SpansLines(ExpressionSyntax expression) : FactEnvelope(() =>
    expression.GetLocation()
        .GetLineSpan() is var span && span.StartLinePosition.Line != span.EndLinePosition.Line
);
