using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports every interface that another interface inherits, except for basic .NET ones such as IDisposable.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceInheritanceRule() : RuleEnvelope(
    "SNIP1004_InterfaceInheritance",
    "An interface inherits no interface",
    "'{0}' inherits '{1}'. Declare the members it needs in '{0}' itself.",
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
            foreach (var parent in new RoleGivingInterfaces(symbol.Interfaces))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(symbol, context.Options)
                            .Value(),
                        symbol.Name,
                        parent.Name
                    )
                );
    }
}
