using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>A rule that reports a member of an interface that has a body.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DefaultImplementationRule() : RuleEnvelope(
    "SNIP1005_DefaultImplementation",
    "An interface member has no body",
    "'{0}.{1}' has a body. Declare it without one, and write the behaviour in a class that implements '{0}'.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (symbol.TypeKind == TypeKind.Interface)
            foreach (var member in
                symbol.GetMembers()
                    .Where(IsImplemented)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(member, context.Options)
                            .Value(),
                        symbol.Name,
                        member.Name
                    )
                );
    }

    /// <summary>Whether the member is a method, operator, property or event with a body.</summary>
    private static bool IsImplemented(ISymbol member) =>
        !member.IsAbstract && !member.IsImplicitlyDeclared &&
        member is IPropertySymbol or IEventSymbol or IMethodSymbol
        {
            MethodKind: MethodKind.Ordinary or MethodKind.UserDefinedOperator or MethodKind.Conversion
        };
}
