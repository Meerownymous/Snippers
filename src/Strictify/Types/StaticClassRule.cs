using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a static class without an extension method, apart from one that starts the program or holds
/// tests.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StaticClassRule() : RuleEnvelope(
    "STRICT1001",
    "A static class holds extension methods",
    "'{0}' is static and holds no extension method. Move its behaviour into a class with an interface, and a constant into the class that reads it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (
            type.TypeKind == TypeKind.Class && type.IsStatic &&
            !HoldsExtensions(type) && !new HoldsEntryPoint(type).Holds() && !new HoldsTests(type).Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(type, context.Options).Value(),
                    type.Name
                )
            );
    }

    private static bool HoldsExtensions(INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(member =>
                member is IMethodSymbol { IsExtensionMethod: true } ||
                new IsExtensionBlock(member).Holds()
            );
}
