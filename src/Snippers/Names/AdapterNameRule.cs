using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports a class named As plus a noun if it doesn't implement an interface with that noun.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AdapterNameRule() : RuleEnvelope(
    "SNIP4013_AdapterName",
    "A class named AsX is an IX",
    "'{0}' says that it gives an I{1}, and it implements none. Name it for what it does and the interface it has, such as ConditionalPrice for an IPrice that asks a condition.",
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
            symbol is { TypeKind: TypeKind.Class, IsStatic: false, IsRecord: false, BaseType.TypeKind: not TypeKind.Error } &&
            Regex.IsMatch(symbol.Name, @"^As\p{Lu}") &&
            symbol.AllInterfaces.All(contract => contract.Name != $"I{symbol.Name.Substring(2)}") &&
            !new IsTestClass(symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(symbol, context.Options)
                        .Value(),
                    symbol.Name,
                    symbol.Name.Substring(2)
                )
            );
    }
}
