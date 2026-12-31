using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Testing;

/// <summary>Rule that reports every member of a test class that isn't a test, even a private one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestClassRule() : RuleEnvelope(
    "SNIP5001_TestClass",
    "A test class holds only tests",
    "'{0}' is no test. Arrange it within the test that needs it, or give it a class of its own beside the tests.",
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
            symbol.TypeKind == TypeKind.Class &&
            new HoldsTests(symbol)
                .Holds()
        )
            foreach (var member in
                symbol.GetMembers()
                    .Where(member =>
                        !member.IsImplicitlyDeclared &&
                        StandsByItself(member) &&
                        !new IsTest(member)
                            .Holds()
                    )
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(member, context.Options)
                            .Value(),
                        member.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)
                    )
                );
    }

    private static bool StandsByItself(ISymbol member) =>
        member is not IMethodSymbol method
        || method.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Ordinary;
}
