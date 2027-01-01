using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>Rule that reports parentheses if the one plain value inside them is on its own line.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NeedlessBreakRule() : RuleEnvelope(
    "SNIP2007_NeedlessBreak",
    "One value stays on the line of its parentheses",
    "{0}",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private const int LONGEST_LINE = 120;

    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var sign in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .SelectMany(NeedlessOpenings)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    sign.GetLocation(),
                    sign.IsKind(SyntaxKind.DotToken)
                        ? "This '.' begins a line after a new object without arguments. Write the call on the line of that object."
                        : $"This '{sign.Text}' holds one value alone. Write the value and its closing sign on this line."
                )
            );
    }

    private static IEnumerable<SyntaxToken> NeedlessOpenings(SyntaxNode node) =>
        node switch
        {
            TypeArgumentListSyntax { Arguments: { Count: 1 } names } list =>
                BrokenOpening(list.LessThanToken, names[0], list.GreaterThanToken),
            TypeParameterListSyntax { Parameters: { Count: 1 } names } list =>
                BrokenOpening(list.LessThanToken, names[0], list.GreaterThanToken),
            InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } call =>
                BrokenCall(call, access.OperatorToken),
            ArgumentListSyntax { Arguments: { Count: 1 } values } list when IsPlain(values[0].Expression) || IsStepOfValues(values[0].Expression) =>
                BrokenOpening(list.OpenParenToken, values[0], list.CloseParenToken),
            ParenthesizedExpressionSyntax group when IsPlain(group.Expression) =>
                BrokenOpening(group.OpenParenToken, group.Expression, group.CloseParenToken),
            IfStatementSyntax choice when IsPlain(choice.Condition) =>
                BrokenOpening(choice.OpenParenToken, choice.Condition, choice.CloseParenToken),
            WhileStatementSyntax loop when IsPlain(loop.Condition) =>
                BrokenOpening(loop.OpenParenToken, loop.Condition, loop.CloseParenToken),
            _ => []
        };

    private static IEnumerable<SyntaxToken> BrokenOpening(SyntaxToken opening, SyntaxNode value, SyntaxToken closing) =>
        new BeginsLine(closing)
            .Holds() &&
        !SpansLines(value) &&
        !IsBrokenNest(value) &&
        !HoldsRemark(
            opening.TrailingTrivia
                .Concat(value.GetLeadingTrivia())
                .Concat(value.GetTrailingTrivia())
                .Concat(closing.LeadingTrivia)
        ) &&
        !IsLong(
            opening,
            value.Span.Length + closing.Span.Length + LengthBehind(closing)
        )
            ? [opening]
            : [];

    private static IEnumerable<SyntaxToken> BrokenCall(InvocationExpressionSyntax call, SyntaxToken sign) =>
        new IsBareCall(call)
            .Holds() &&
        !GoesOn(call) &&
        new BeginsLine(sign)
            .Holds() &&
        !HoldsRemark(
            sign.GetPreviousToken()
                .TrailingTrivia
                .Concat(sign.LeadingTrivia)
        ) &&
        !IsLong(
            sign.GetPreviousToken(),
            call.Span.End - sign.SpanStart + LengthBehind(call.GetLastToken())
        )
            ? [sign]
            : [];

    private static bool IsStepOfValues(ExpressionSyntax value) =>
        value switch
        {
            LambdaExpressionSyntax { ExpressionBody: { } } => new StepDepth(value)
                .Value() == 0,
            MemberAccessExpressionSyntax access => IsStepOfValues(access.Expression),
            BaseObjectCreationExpressionSyntax { Initializer: null } or InvocationExpressionSyntax =>
                new IsOneStep(value)
                    .Holds(),
            _ => false
        };

    private static bool IsBrokenNest(SyntaxNode value) =>
        new BeginsLine(value.GetFirstToken())
            .Holds() &&
        value.DescendantNodesAndSelf()
            .OfType<AnonymousFunctionExpressionSyntax>()
            .Any(outer =>
                outer.Body
                    .DescendantNodesAndSelf()
                    .OfType<AnonymousFunctionExpressionSyntax>()
                    .Any()
            );

    private static bool GoesOn(ExpressionSyntax call) =>
        call.Parent is ExpressionSyntax whole &&
        whole.SpanStart == call.SpanStart &&
        new IsLink(whole)
            .Holds() &&
        (!whole.IsKind(SyntaxKind.SuppressNullableWarningExpression) || GoesOn(whole));

    private static bool SpansLines(SyntaxNode value) =>
        value.GetLocation()
            .GetLineSpan() is var span && span.StartLinePosition.Line != span.EndLinePosition.Line;

    private static bool IsPlain(ExpressionSyntax value) =>
        value switch
        {
            LiteralExpressionSyntax or NameSyntax or PredefinedTypeSyntax or ThisExpressionSyntax => true,
            BaseExpressionSyntax => true,
            MemberAccessExpressionSyntax access => IsPlain(access.Expression),
            InvocationExpressionSyntax { ArgumentList.Arguments.Count: 0 } call => IsPlain(call.Expression),
            ObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0, Initializer: null } => true,
            ImplicitObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0, Initializer: null } => true,
            _ => false
        };

    private static bool IsLong(SyntaxToken lineEnd, int joined) =>
        lineEnd.GetLocation()
            .GetLineSpan()
            .EndLinePosition
            .Character + joined > LONGEST_LINE;

    private static int LengthBehind(SyntaxToken sign)
    {
        var behind = TokensBehind(sign)
            .ToList();
        var closing = behind.TakeWhile(IsClosingSign)
            .ToList();
        return (behind.Skip(closing.Count)
            .Take(1)
            .Any(MayBeginLine)
                ? closing
                : behind
        ).DefaultIfEmpty(sign)
            .Last()
            .Span.End - sign.Span.End;
    }

    private static IEnumerable<SyntaxToken> TokensBehind(SyntaxToken sign)
    {
        for (var next = sign.GetNextToken();
            next.Span.Length > 0 &&
            !new BeginsLine(next)
                .Holds();
            next = next.GetNextToken()
        )
            yield return next;
    }

    private static bool IsClosingSign(SyntaxToken token) =>
        token.Kind() is SyntaxKind.CloseParenToken or SyntaxKind.CloseBracketToken or SyntaxKind.ExclamationToken;

    private static bool MayBeginLine(SyntaxToken token) =>
        token.Parent is ConditionalAccessExpressionSyntax ||
        token.IsKind(SyntaxKind.DotToken) &&
        token.Parent is ExpressionSyntax access &&
        new IsCalled(access)
            .Holds();

    private static bool HoldsRemark(IEnumerable<SyntaxTrivia> between) =>
        between.Any(trivia =>
            trivia.IsDirective ||
            trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
            trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
        );
}
