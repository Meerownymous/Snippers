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
            IsAuthored(symbol, context.Options) &&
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

    /// <summary>Whether an author declared the symbol by its name.</summary>
    private static bool IsAuthored(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        // An extension block of C# 14 is a type without a name.
        symbol.CanBeReferencedByName &&
        symbol.DeclaringSyntaxReferences
            .Where(part =>
                !new IsGenerated(part.SyntaxTree, options)
                    .Holds()
            )
            // Top-level statements are a part of Program, which the web SDK makes public in a generated file.
            .Any(part =>
                !part.GetSyntax()
                    .IsKind(SyntaxKind.CompilationUnit)
            );
}
