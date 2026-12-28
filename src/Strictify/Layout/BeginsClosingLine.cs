using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether the closing sign has nothing but closing signs before it on its line.</summary>
public sealed class BeginsClosingLine(SyntaxToken closingSign) : FactEnvelope(() =>
    new BeginsLine(closingSign)
        .Holds() ||
    new FollowsClosingLine(closingSign)
        .Holds()
);
