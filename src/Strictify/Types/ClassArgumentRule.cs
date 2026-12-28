using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class of the code as a type argument, and passes the classes of packages and of the SDK.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClassArgumentRule() : RuleEnvelope(
    "STRICT1019",
    "A type argument is an interface or a record",
    "'{0}' is a class and stands here as a type argument. Name the interface that it implements, or make it a record if it is pure data.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        list => Report(list, (TypeArgumentListSyntax)list.Node, descriptor),
        SyntaxKind.TypeArgumentList
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, TypeArgumentListSyntax list, DiagnosticDescriptor descriptor)
    {
        // The analyzer walks the crefs of a doc comment too.
        foreach (var argument in list.Arguments.Where(_ => !list.IsPartOfStructuredTrivia()))
            if (context.SemanticModel.GetTypeInfo(argument).Type is { TypeKind: TypeKind.Class, IsRecord: false } type &&
                new IsOfTheCode(type.ContainingAssembly, context.Compilation, context.Options).Holds() &&
                !IsNamedByItself(type, argument, context.ContainingSymbol) &&
                !IsNameAlone(list, argument, context) &&
                !IsClassByLaw(type)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        argument.GetLocation(),
                        type.Name
                    )
                );
    }

    /// <summary>Whether the class names itself among what it implements, as a class with IEquatable does.</summary>
    private static bool IsNamedByItself(ITypeSymbol type, TypeSyntax argument, ISymbol? declaration) =>
        argument.Ancestors()
            .Any(ancestor => ancestor.IsKind(SyntaxKind.BaseList) || ancestor.IsKind(SyntaxKind.ExplicitInterfaceSpecifier))
        && declaration is { } holder
        && new[] { holder, holder.ContainingType }
            .Contains(type, SymbolEqualityComparer.Default);

    /// <summary>Whether the type that takes the argument has no value of it, so there is nothing to swap.</summary>
    private static bool IsNameAlone(TypeArgumentListSyntax list, TypeSyntax argument, SyntaxNodeAnalysisContext context) =>
        list.Parent is GenericNameSyntax taker
        && context.SemanticModel.GetSymbolInfo(taker, context.CancellationToken).Symbol is INamedTypeSymbol
        {
            OriginalDefinition: { } generic
        }
        && generic.TypeParameters
            .Skip(list.Arguments.IndexOf(argument))
            .Take(1)
            .Any(parameter => new IsWithoutValue(parameter, generic).Holds());

    /// <summary>Whether the language asks for a base class, so no interface and no record can stand in.</summary>
    private static bool IsClassByLaw(ITypeSymbol type) =>
        type.BaseType is { } parent
        && new Lineage(parent)
            .Any(ancestor => ancestor.ToDisplayString() is "System.Exception" or "System.Attribute");
}
