using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports a public class, record or interface without a doc comment, and passes a test class.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PublicDocumentationRule() : RuleEnvelope(
    "SNIP1014_PublicDocumentation",
    "A public type carries a doc comment",
    "'{0}' has no doc comment. Say in one sentence what it is and how it behaves.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (
            new IsPubliclyVisible(symbol)
                .Holds() &&
            IsNamedByAuthor(symbol, context.Options) &&
            !new IsDocumented(symbol)
                .Holds() &&
            !new IsTestClass(symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name
                )
            );
    }

    private static bool IsNamedByAuthor(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        symbol.CanBeReferencedByName &&
        symbol.DeclaringSyntaxReferences
            .Any(part =>
                !new IsGenerated(part.SyntaxTree, options)
                    .Holds() &&
                !part.GetSyntax()
                    .IsKind(SyntaxKind.CompilationUnit)
            );
}
