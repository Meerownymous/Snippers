using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers;

/// <summary>Whether the trivia is a doc comment, even in a project without a documentation file.</summary>
public sealed class IsDocComment(SyntaxTrivia trivia) : FactEnvelope(() =>
    trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) ||
    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) && Begins(trivia, "///") && !Begins(trivia, "////") ||
    trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) && Begins(trivia, "/**") &&
    !Begins(trivia, "/***") && !Begins(trivia, "/**/")
)
{
    private static bool Begins(SyntaxTrivia trivia, string signs) =>
        trivia.ToString()
            .StartsWith(signs, StringComparison.Ordinal);
}
