using Microsoft.CodeAnalysis;

namespace Snippers.Layout;

/// <summary>Whether nothing but closing brackets comes before this one on its line.</summary>
public sealed class BeginsClosingLine(SyntaxToken closingSign) : FactEnvelope(() =>
    new BeginsLine(closingSign)
        .Holds() ||
    new FollowsClosingLine(closingSign)
        .Holds()
);
