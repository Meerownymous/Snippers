using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Testing;

/// <summary>A rule that reports each member of a test class that is no test, whoever can see it.</summary>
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
                        IsDeclaration(member) &&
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

    /// <summary>Whether the member is one by itself, which the accessor of a property is not.</summary>
    private static bool IsDeclaration(ISymbol member) =>
        member is not IMethodSymbol method
        || method.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Ordinary;
}
