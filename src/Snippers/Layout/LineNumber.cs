using Microsoft.CodeAnalysis;

namespace Snippers.Layout;

/// <summary>Number of the line where the token begins, counted from one.</summary>
public sealed class LineNumber(SyntaxToken token) : ScalarEnvelope<int>(() =>
    token.GetLocation()
        .GetLineSpan()
        .StartLinePosition
        .Line + 1
);
