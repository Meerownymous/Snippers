using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

// With this attribute, the compiler warns about each public member that has a class of Roslyn.
[assembly: CLSCompliant(true)]

namespace Strict;

/// <summary>Rule that reports each class.</summary>
[CLSCompliant(false)]
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClassRule() : RuleEnvelope(
    "STRICT1_Class",
    "No class",
    "'{0}' is a class",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(
        Report,
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        if (symbol.TypeKind == TypeKind.Class)
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name
                )
            );
    }
}
