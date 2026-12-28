using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>A rule that reports a step that shares its line with another one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StepLineRule() : RuleEnvelope(
    "SNIP2005_StepLine",
    "A line holds one step",
    "A step shares this line with another one. Begin a new line with '{0}'.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var token in
            new CrowdedTokens(
                context.Tree.GetRoot(context.CancellationToken)
            )
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    token.GetLocation(),
                    FirstLine(token.Text)
                )
            );
    }

    /// <summary>The text up to its first line break.</summary>
    private static string FirstLine(string text) =>
        // A string may span lines, and a message is one line.
        text.Split('\r', '\n')
            .First();

    /// <summary>Each token under this node that begins a step and shares its line with what is before it.</summary>
    private sealed class CrowdedTokens(SyntaxNode root) : IEnumerable<SyntaxToken>
    {
        public IEnumerator<SyntaxToken> GetEnumerator() =>
            root.DescendantNodesAndSelf(node => !IsOnePiece(node))
                .SelectMany(Starts)
                .Where(token =>
                    !new BeginsLine(token)
                        .Holds()
                ).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Whether the node is written as one piece, whatever it calls.</summary>
        private static bool IsOnePiece(SyntaxNode node) =>
            node is InterpolatedStringExpressionSyntax or AttributeListSyntax;

        /// <summary>The tokens that the node wants at the beginning of a line.</summary>
        private static IEnumerable<SyntaxToken> Starts(SyntaxNode node) =>
            node switch
            {
                ArgumentListSyntax list => Items(list.Arguments),
                CollectionExpressionSyntax collection => Items(collection.Elements),
                LambdaExpressionSyntax { ExpressionBody: { } body } => Body(body),
                ArrowExpressionClauseSyntax arrow => Body(arrow.Expression),
                ForEachStatementSyntax loop => Body(loop.Expression),
                ForEachVariableStatementSyntax loop => Body(loop.Expression),
                ExpressionSyntax end => LaterCalls(end),
                _ => []
            };

        /// <summary>Every item of a list that holds a step, apart from a lambda that is alone in it.</summary>
        private static IEnumerable<SyntaxToken> Items(IReadOnlyList<SyntaxNode> items) =>
            items.Any(item =>
                new StepDepth(item)
                    .Value() > 0
            ) && !IsLoneLambda(items)
                    ? items.Select(item => item.GetFirstToken())
                    : [];

        private static bool IsLoneLambda(IReadOnlyList<SyntaxNode> items) =>
            items.Count == 1 && items[0] is ArgumentSyntax { Expression: AnonymousFunctionExpressionSyntax };

        /// <summary>The start of a body that holds more than one step: behind its await, unless that one begins a line.</summary>
        private static IEnumerable<SyntaxToken> Body(ExpressionSyntax body) =>
            HoldsSeveralSteps(body)
                ? [
                    Start(body)]
                : [];

        private static bool HoldsSeveralSteps(ExpressionSyntax body) =>
            new StepDepth(body)
                .Value() > 1 ||
            new Steps(body)
                .Value() > 1;

        private static SyntaxToken Start(ExpressionSyntax body) =>
            body is AwaitExpressionSyntax wait &&
            !new BeginsLine(wait.AwaitKeyword)
                .Holds()
                    ? wait.Expression.GetFirstToken()
                    : body.GetFirstToken();

        /// <summary>The sign of every later call that follows no closing line, in a chain that starts at no spelled-out value.</summary>
        private static IEnumerable<SyntaxToken> LaterCalls(ExpressionSyntax end) =>
            new ChainLinks(end)
                .Where(link =>
                    link.IsLaterCall &&
                    !new IsSpelledOut(link.Start)
                        .Holds() &&
                    !new FollowsClosingLine(link.Sign)
                        .Holds()
                ).Select(link => link.Sign);
    }
}
