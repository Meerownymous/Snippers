using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Layout;

/// <summary>Whether there is a directive such as #if between this token and the one before it.</summary>
public sealed class FollowsDirective(SyntaxToken token) : FactEnvelope(() =>
    token.LeadingTrivia.Any(trivia => trivia.IsDirective)
);
