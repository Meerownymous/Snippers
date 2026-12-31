using Microsoft.CodeAnalysis;

namespace Snippers.Layout;

/// <summary>Whether the token begins the line right after a line of only closing brackets.</summary>
public sealed class IsBelowClosingLine(SyntaxToken token) : FactEnvelope(() =>
    new FollowsClosingLine(token)
        .Holds() &&
    new LineNumber(token)
        .Value() ==
    new LineNumber(token.GetPreviousToken())
        .Value() + 1
);
