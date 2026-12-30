using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports a Func parameter or field if its name doesn't say what it makes and from what.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FunctionNameRule() : RuleEnvelope(
    "SNIP4005_FunctionName",
    "A function is named for what it makes of what",
    "'{0}' makes one thing of another. Name both, such as 'ordersAsInvoices' for a Func<IOrders, IInvoices>.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, descriptor),
        SymbolKind.Parameter,
        SymbolKind.Field
    )
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (!context.Symbol.IsImplicitlyDeclared
            && !Regex.IsMatch(context.Symbol.Name, @"[\p{Ll}\d]As\p{Lu}")
            && MakesOneOfAnother(context.Symbol)
            && !new IsImposed(context.Symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(context.Symbol, context.Options)
                        .Value(),
                    context.Symbol.Name
                )
            );
    }

    private static bool MakesOneOfAnother(ISymbol symbol) =>
        symbol switch
        {
            IParameterSymbol parameter => IsConversion(parameter.Type),
            IFieldSymbol field => IsConversion(field.Type),
            _ => false
        };

    private static bool IsConversion(ITypeSymbol declared) =>
        declared is INamedTypeSymbol { Name: "Func", Arity: 2 } function
        && function.ContainingNamespace.ToDisplayString() == "System"
        && IsNameable(
            WithoutTask(function.TypeArguments[1])
        );

    private static bool IsNameable(ITypeSymbol made) =>
        made is not ITypeParameterSymbol
        && made.SpecialType != SpecialType.System_Boolean
        && !IsTask(made);

    private static ITypeSymbol WithoutTask(ITypeSymbol result) =>
        result is INamedTypeSymbol { Arity: 1 } task && IsTask(task)
            ? task.TypeArguments[0]
            : result;

    private static bool IsTask(ITypeSymbol result) =>
        result.Name is "Task" or "ValueTask"
        && result.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
}
