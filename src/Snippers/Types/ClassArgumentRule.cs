using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a class of the code as a generic argument, and passes the classes of packages and of the SDK.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClassArgumentRule() : RuleEnvelope(
    "SNIP1019_ClassArgument",
    "A type argument is an interface or a record",
    "'{0}' is a class and stands here as a generic argument. Name the interface that it implements, or make it a record if it is pure data.",
    DiagnosticSeverity.Error,
    new NodeInspection<TypeArgumentListSyntax>(
        Report,
        SyntaxKind.TypeArgumentList
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, TypeArgumentListSyntax list, DiagnosticDescriptor descriptor)
    {
        foreach (var argument in list.Arguments.Where(_ => !list.IsPartOfStructuredTrivia()))
            if (context.SemanticModel.GetTypeInfo(argument).Type is { TypeKind: TypeKind.Class, IsRecord: false } symbol &&
                new IsOfTheCode(symbol.ContainingAssembly, context.Compilation, context.Options)
                    .Holds() &&
                !NamesItself(symbol, argument, context) &&
                !TakesNoValue(list, argument, context) &&
                !RequiresBaseClass(symbol)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        argument.GetLocation(),
                        symbol.Name
                    )
                );
    }

    private static bool NamesItself(ITypeSymbol symbol, TypeSyntax argument, SyntaxNodeAnalysisContext context) =>
        argument.Ancestors()
            .Any(ancestor => ancestor.IsKind(SyntaxKind.BaseList) || ancestor.IsKind(SyntaxKind.ExplicitInterfaceSpecifier))
        && context.ContainingSymbol is { } holder
        && new[] { holder, holder.ContainingType }
            .Contains(symbol, SymbolEqualityComparer.Default);

    private static bool TakesNoValue(TypeArgumentListSyntax list, TypeSyntax argument, SyntaxNodeAnalysisContext context) =>
        list.Parent is GenericNameSyntax taker
        && context.SemanticModel.GetSymbolInfo(taker, context.CancellationToken).Symbol is INamedTypeSymbol
        {
            OriginalDefinition: { } generic
        }
        && generic.TypeParameters
            .Skip(
                list.Arguments.IndexOf(argument)
            ).Take(1)
            .Any(parameter =>
                new IsWithoutValue(parameter, generic)
                    .Holds()
            );

    private static bool RequiresBaseClass(ITypeSymbol symbol) =>
        symbol.BaseType is { } parent
        && new Lineage(parent)
            .Any(ancestor => ancestor.ToDisplayString() is "System.Exception" or "System.Attribute");
}
