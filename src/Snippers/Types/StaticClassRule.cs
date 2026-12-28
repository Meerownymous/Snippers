using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a static class without an extension method, apart from one that starts the program or holds
/// tests.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StaticClassRule() : RuleEnvelope(
    "SNIP1001_StaticClass",
    "A static class holds extension methods",
    "'{0}' is static and holds no extension method. Move its behaviour into a class with an interface, and a constant into the class that reads it.",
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
            symbol.TypeKind == TypeKind.Class && symbol.IsStatic &&
            !HoldsExtensions(symbol) &&
            !new HoldsEntryPoint(symbol)
                .Holds() &&
            !new HoldsTests(symbol)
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

    private static bool HoldsExtensions(INamedTypeSymbol symbol) =>
        symbol.GetMembers()
            .Any(member =>
                member is IMethodSymbol { IsExtensionMethod: true } ||
                new IsExtensionBlock(member)
                    .Holds()
            );
}
