using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Flow;

/// <summary>
/// Rule that reports every return statement after the first one in a method, an accessor, a local function or a lambda.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SingleReturnRule() : RuleEnvelope(
    "SNIP3001_SingleReturn",
    "A method holds one return statement",
    "This is a further return. {0}",
    DiagnosticSeverity.Warning,
    new NodeInspection<ReturnStatementSyntax>(
        Report,
        SyntaxKind.ReturnStatement
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, ReturnStatementSyntax statement, DiagnosticDescriptor descriptor)
    {
        if (!IsFirst(statement))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    statement.GetLocation(),
                    statement.Expression is null
                        ? "Put the rest of the work under a condition."
                        : "Choose the value in one expression, such as a conditional or a switch, or carry it to one return in a local."
                )
            );
    }

    private static bool IsFirst(ReturnStatementSyntax statement) =>
        statement == FirstReturn(
            EnclosingCallable(statement)
        );

    private static SyntaxNode EnclosingCallable(ReturnStatementSyntax statement) =>
        statement.Ancestors()
            .First(node => IsCallable(node) || node is CompilationUnitSyntax);

    private static ReturnStatementSyntax FirstReturn(SyntaxNode callable) =>
        callable.DescendantNodes(node => node == callable || !IsCallable(node))
            .OfType<ReturnStatementSyntax>()
            .First();

    private static bool IsCallable(SyntaxNode node) =>
        node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or
            AnonymousFunctionExpressionSyntax;
}
