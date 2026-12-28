using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports an interface that declares no method, property or event.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MarkerInterfaceRule() : RuleEnvelope(
    "SNIP1006_MarkerInterface",
    "An interface declares members",
    "'{0}' declares no member. Give it the methods that its callers use, or remove it.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (symbol.TypeKind == TypeKind.Interface && !DeclaresBehaviour(symbol))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name
                )
            );
    }

    private static bool DeclaresBehaviour(INamedTypeSymbol symbol) =>
        symbol.GetMembers()
            .Any(IsBehaviour);

    /// <summary>Whether the member is a method, property or event that the code declares.</summary>
    private static bool IsBehaviour(ISymbol member) =>
        // A static field brings a constructor that nobody wrote.
        !member.IsImplicitlyDeclared && member is IMethodSymbol or IPropertySymbol or IEventSymbol;
}
