using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Layout;

/// <summary>Whether the token comes right after a closing bracket that has only closing brackets before it on its line.</summary>
public sealed class FollowsClosingLine(SyntaxToken token) : FactEnvelope(() =>
    IsClosingSign(token.GetPreviousToken()) &&
    new BeginsClosingLine(token.GetPreviousToken())
        .Holds()
)
{
    private static bool IsClosingSign(SyntaxToken token) =>
        token.IsKind(SyntaxKind.CloseParenToken) ||
        token.IsKind(SyntaxKind.CloseBracketToken) ||
        token.IsKind(SyntaxKind.CloseBraceToken);
}
