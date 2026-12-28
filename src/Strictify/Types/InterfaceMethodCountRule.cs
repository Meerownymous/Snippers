using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports an interface that declares more than five methods.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceMethodCountRule() : RuleEnvelope(
    "STRICT1013",
    "An interface has at most five methods",
    "'{0}' declares {1} methods, and five are the most. Split it by what its callers need, or join methods that answer one question.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private const int MAX_METHODS = 5;

    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        var count = symbol.GetMembers()
            .OfType<IMethodSymbol>()
            .Count(method => method.MethodKind == MethodKind.Ordinary);
        if (symbol.TypeKind == TypeKind.Interface && count > MAX_METHODS)
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    count
                )
            );
    }
}
