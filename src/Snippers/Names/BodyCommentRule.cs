using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>A rule that reports an ordinary comment inside a class, less one that gives the reason of a pragma.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BodyCommentRule() : RuleEnvelope(
    "SNIP4012_BodyComment",
    "The names in a body tell its steps",
    "A comment stands inside this type. Name the step for what the comment says, or hold it with a test.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var comment in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes(node => node is not TypeDeclarationSyntax)
                .OfType<TypeDeclarationSyntax>()
                .SelectMany(outermost =>
                    outermost.DescendantTokens()
                        .Skip(1)
                ).SelectMany(Comments)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, comment.GetLocation())
            );
    }

    private static IEnumerable<SyntaxTrivia> Comments(SyntaxToken token) =>
        LeadingComments(token)
            .Take(1)
            .Concat(
                token.TrailingTrivia.Where(IsOrdinaryComment)
            );

    private static IEnumerable<SyntaxTrivia> LeadingComments(SyntaxToken token) =>
        token.LeadingTrivia.Any(SyntaxKind.PragmaWarningDirectiveTrivia) ||
        new HasCommentPlace(token)
            .Holds()
                ? Enumerable.Empty<SyntaxTrivia>()
                : token.LeadingTrivia.Where(IsOrdinaryComment);

    private static bool IsOrdinaryComment(SyntaxTrivia trivia) =>
        (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)) &&
        !new IsDocComment(trivia)
            .Holds();
}
