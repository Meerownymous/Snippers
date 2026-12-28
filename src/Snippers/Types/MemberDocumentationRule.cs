using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a public interface member and a public extension method without a doc comment.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MemberDocumentationRule() : RuleEnvelope(
    "SNIP1015_MemberDocumentation",
    "An interface member and an extension method carry a doc comment",
    "'{0}.{1}' has no doc comment. Say in one sentence what it answers or does, and name the exception it throws.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new SymbolInspection<IMethodSymbol>(
            ReportMethod,
            SymbolKind.Method
        ),
        new SymbolInspection<ISymbol>(
            (symbol, _, descriptor) => ReportInterfaceMember(symbol, descriptor),
            SymbolKind.Property,
            SymbolKind.Event
        )
    )
)
{
    private static void ReportMethod(SymbolAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        if (method.MethodKind == MethodKind.Ordinary &&
            (IsOfAnInterface(method) || method.IsExtensionMethod) &&
            !IsPartialBody(method) &&
            !HasDocumentedBody(method)
        )
            Report(context, descriptor);
    }

    private static void ReportInterfaceMember(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (IsOfAnInterface(context.Symbol))
            Report(context, descriptor);
    }

    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (
            new IsPubliclyVisible(context.Symbol)
                .Holds() &&
            !context.Symbol.IsImplicitlyDeclared &&
            !new IsDocumented(context.Symbol)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(context.Symbol, context.Options)
                        .Value(),
                    context.Symbol.ContainingType.Name,
                    context.Symbol.Name
                )
            );
    }

    private static bool IsOfAnInterface(ISymbol member) => member.ContainingType.TypeKind == TypeKind.Interface;

    /// <summary>Whether it is the body of a partial method.</summary>
    private static bool IsPartialBody(IMethodSymbol method) =>
        method.PartialDefinitionPart is { };

    /// <summary>Whether it is the declaration of a partial method whose body has a doc comment.</summary>
    private static bool HasDocumentedBody(IMethodSymbol method) =>
        method.PartialImplementationPart is { } body &&
        new IsDocumented(body)
            .Holds();
}
