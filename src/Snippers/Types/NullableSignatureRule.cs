using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports a question mark in one of your own signatures, except for the values of a record.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullableSignatureRule() : RuleEnvelope(
    "SNIP1026_NullableSignature",
    "No signature takes or gives null",
    "'{0}' lets null travel through the code. Hold what may be missing in a collection, whose emptiness says so, or name the missing case with a type of its own, in a OneOf for example. Turn the null of a third-party API into either in the expression that calls it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        nullable => Report(nullable, descriptor),
        SyntaxKind.NullableType
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var place = context.Node
            .Ancestors()
            .First(ancestor =>
                ancestor is StatementSyntax or MemberDeclarationSyntax or CompilationUnitSyntax
                || ancestor is ExpressionSyntax and not TypeSyntax
            );
        if (
            place is LocalFunctionStatementSyntax or MemberDeclarationSyntax &&
            !IsValueOfRecord(place) &&
            !IsForeignSignature(context, place)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Node.GetLocation(),
                    context.Node.ToString()
                )
            );
    }

    private static bool IsValueOfRecord(SyntaxNode declaration) =>
        declaration is RecordDeclarationSyntax ||
        declaration is PropertyDeclarationSyntax or ConstructorDeclarationSyntax &&
        declaration.Parent is RecordDeclarationSyntax;

    private static bool IsForeignSignature(SyntaxNodeAnalysisContext context, SyntaxNode declaration) =>
        context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is { } member
        && (OverridesUnknownMember(member) || IsForeignSignature(member, context.Compilation, context.Options));

    private static bool OverridesUnknownMember(ISymbol member) =>
        member.IsOverride
        && !new OriginalMembers(member)
            .Any();

    private static bool IsForeignSignature(ISymbol member, Compilation compilation, AnalyzerOptions options) =>
        new OriginalMembers(member)
            .Any(original =>
                !new IsOfTheCode(original.ContainingAssembly, compilation, options)
                    .Holds()
                || IsForeignSignature(original, compilation, options)
            );
}
