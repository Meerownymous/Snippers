using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether the token comes next to a closing line and begins the line right under it.</summary>
public sealed class IsBelowClosingLine(SyntaxToken token) : FactEnvelope(() =>
    new FollowsClosingLine(token)
        .Holds() &&
    new LineNumber(token)
        .Value() ==
    new LineNumber(token.GetPreviousToken())
        .Value() + 1
);
