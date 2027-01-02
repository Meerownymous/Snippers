using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the expression begins on the line where an if or a while opens the one condition around it.</summary>
public sealed class SharesConditionLine(ExpressionSyntax start) : FactEnvelope(() =>
    start.Ancestors()
        .SelectMany(statement => new OneCondition(statement))
        .Any(condition =>
            condition.Value
                .Span
                .Contains(start.Span) &&
            new LineNumber(condition.Opening)
                .Value() == new LineNumber(start.GetFirstToken())
                    .Value()
        )
);
