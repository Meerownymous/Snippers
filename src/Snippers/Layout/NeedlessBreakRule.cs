using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Snippers.Layout;

/// <summary>Rule that reports parentheses if the one value inside them begins on a line of its own.</summary>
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
                    Advice(sign)
                )
            );
    }

    private static string Advice(SyntaxToken sign) =>
        (sign.Kind(), OpensBrokenCondition(sign)) switch
        {
            _ when sign.Parent is CommonForEachStatementSyntax =>
                "This '(' stands alone on its line. Write the variable and 'in' behind it, and begin a long source below them.",
            (SyntaxKind.DotToken, _) =>
                "This '.' begins a line after a new object without arguments. Write the call on the line of that object.",
            (_, true) =>
                "This '(' holds one condition. Begin it on this line, and leave its ')' alone on the line below.",
            _ => $"This '{sign.Text}' holds one value alone. Write the value and its closing sign on this line."
        };

    private static bool OpensBrokenCondition(SyntaxToken sign) =>
        new[] { sign.Parent }
            .OfType<StatementSyntax>()
            .SelectMany(statement => new OneCondition(statement))
            .Any(condition => SpansLines(condition.Value));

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
            CommonForEachStatementSyntax loop => LateVariable(loop),
            StatementSyntax statement => new OneCondition(statement)
                .SelectMany(condition =>
                    SpansLines(condition.Value)
                        ? LateBeginning(condition.Opening, condition.Value)
                        : BrokenOpening(condition.Opening, condition.Value, condition.Closing)
                ),
            _ => []
        };

    private static IEnumerable<SyntaxToken> LateVariable(CommonForEachStatementSyntax loop)
    {
        var variable = loop.OpenParenToken.GetNextToken();
        return new BeginsLine(variable)
            .Holds() &&
        !HoldsRemark(loop.OpenParenToken.TrailingTrivia.Concat(variable.LeadingTrivia)) &&
        !IsLong(
            loop.OpenParenToken,
            FirstLineLength(
                loop.SyntaxTree
                    .GetText()
                    .ToString(TextSpan.FromBounds(variable.SpanStart, loop.InKeyword.Span.End))
            )
        )
            ? [loop.OpenParenToken]
            : [];
    }

    private static IEnumerable<SyntaxToken> LateBeginning(SyntaxToken opening, ExpressionSyntax condition) =>
        new BeginsLine(condition)
            .Holds() &&
        BreaksAtCall(condition) &&
        !HoldsRemark(opening.TrailingTrivia.Concat(condition.GetLeadingTrivia())) &&
        !IsLong(
            opening,
            FirstLineLength(condition.ToString())
        )
            ? [opening]
            : [];

    private static bool BreaksAtCall(ExpressionSyntax condition) =>
        condition.DescendantTokens()
            .Skip(1)
            .Where(token =>
                new BeginsLine(token)
                    .Holds()
            ).Take(1)
            .Any(token => token.IsKind(SyntaxKind.DotToken) || token.Parent is ConditionalAccessExpressionSyntax);

    private static int FirstLineLength(string code) =>
        code.Split('\r', '\n')
            .First()
            .Length;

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
