using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Strictify.Names;

/// <summary>An inspection of each doc comment, also in a project without a documentation file, which reports every fault found in it.</summary>
public sealed class CommentInspection(
    Func<string, SyntaxToken, AnalyzerOptions, IEnumerable<object[]>> faults
) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterSyntaxTreeAction(
            file => Report(file, faults, finding)
        );

    private static void Report(
        SyntaxTreeAnalysisContext context,
        Func<string, SyntaxToken, AnalyzerOptions, IEnumerable<object[]>> faults,
        DiagnosticDescriptor descriptor
    )
    {
        var text = context.Tree.GetText(context.CancellationToken);
        // A doc comment documents what follows it, so it lies ahead of a token.
        foreach (var token in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantTokens()
                .Where(token => token.HasLeadingTrivia)
        )
            foreach (var comment in Comments(token))
                foreach (var fault in
                    faults(
                        text.ToString(comment),
                        token,
                        context.Options
                    )
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            Location.Create(context.Tree, comment),
                            fault
                        )
                    );
    }

    /// <summary>The doc comments ahead of a token, the lines of one comment as one.</summary>
    private static IEnumerable<TextSpan> Comments(SyntaxToken token) =>
        // Without a documentation file each line is a comment by itself. Along neighbouring lines, the line less the
        // index stays the same.
        token.LeadingTrivia
            .Where(trivia =>
                new IsDocComment(trivia)
                    .Holds()
            ).Select((comment, index) => (comment, block: Line(comment) - index))
            .GroupBy(line => line.block, line => line.comment.FullSpan)
            .Select(lines =>
                TextSpan.FromBounds(
                    lines.First().Start,
                    lines.Last().End
                )
            );

    private static int Line(SyntaxTrivia comment) =>
        comment.GetLocation()
            .GetLineSpan()
            .StartLinePosition
            .Line;
}
