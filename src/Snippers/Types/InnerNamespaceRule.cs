using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports a name from an inner namespace of another project, unless it is a test project.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InnerNamespaceRule() : RuleEnvelope(
    "SNIP1033_InnerNamespace",
    "Only its own project names what is in an inner namespace",
    "'{0}' is from {1}, an inner namespace of '{2}'. Use what '{2}' hands out instead.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSemanticModelAction(file => Report(file, descriptor))
)
{
    private static void Report(SemanticModelAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var namespaces = new ListedNames(
            context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.SemanticModel.SyntaxTree),
            "snippers.inner_namespaces"
        ).Where(space =>
            new IsReferencedNamespace(space, context.SemanticModel.Compilation)
                .Holds()
        ).ToArray();
        if (namespaces.Length > 0 && !IsForTests(context.Options))
            foreach (var node in
                context.SemanticModel
                    .SyntaxTree
                    .GetRoot(context.CancellationToken)
                    .DescendantNodes()
            )
                foreach (var symbol in
                    NamedSymbols(node, context.SemanticModel, context.CancellationToken)
                        .Where(symbol => IsForbidden(symbol, namespaces, context.SemanticModel.Compilation))
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            node.GetLocation(),
                            symbol.Name,
                            symbol.ContainingNamespace.ToDisplayString(),
                            symbol.ContainingAssembly.Name
                        )
                    );
    }

    private static bool IsForTests(AnalyzerOptions options) =>
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GlobalOptions,
            "build_property.IsTestProject"
        ).Contains("true", StringComparer.OrdinalIgnoreCase);

    private static IEnumerable<INamedTypeSymbol> NamedSymbols(
        SyntaxNode node,
        SemanticModel model,
        CancellationToken token
    ) =>
        node is SimpleNameSyntax or ImplicitObjectCreationExpressionSyntax
            ? model.GetSymbolInfo(node, token).Symbol switch
            {
                INamedTypeSymbol named when node is GenericNameSyntax => new[] { named },
                ITypeSymbol aliased => new NamedParts(aliased),
                IMethodSymbol { MethodKind: MethodKind.Constructor } constructor => new[] { constructor.ContainingType },
                _ => Enumerable.Empty<INamedTypeSymbol>()
            }
            : Enumerable.Empty<INamedTypeSymbol>();

    private static bool IsForbidden(INamedTypeSymbol symbol, string[] namespaces, Compilation compilation) =>
        symbol.TypeKind != TypeKind.Enum
        && !SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly)
        && new IsWithinNamespace(symbol, namespaces)
            .Holds();
}
