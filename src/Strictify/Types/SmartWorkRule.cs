using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports an extension method that does more than build an object or make one call.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SmartWorkRule() : RuleEnvelope(
    "STRICT1025",
    "An extension method only wraps",
    "'{0}' does more than wrap what it extends. Move the work into a class, and let the method build that class or make one call.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationBlockAction(blocks => Report(blocks, descriptor))
)
{
    /// <summary>The kind of a block `extension(…)` of C# 14.</summary>
    private const TypeKind EXTENSION_BLOCK =
        // The compiler of these rules does not name that kind yet.
        (TypeKind)14;

    private static void Report(OperationBlockAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (IsExtension(context.OwningSymbol))
            foreach (
                var place in
                context.OperationBlocks
                    .OfType<IBlockOperation>()
                    .SelectMany(body => WorkPlaces(body, context))
                    .Take(1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        place,
                        AuthoredName(context.OwningSymbol)
                    )
                );
    }

    private static bool IsExtension(ISymbol member) =>
        member is IMethodSymbol { IsExtensionMethod: true } or { ContainingType.TypeKind: EXTENSION_BLOCK };

    private static IEnumerable<Location> WorkPlaces(IBlockOperation body, OperationBlockAnalysisContext context) =>
        body.Operations.Length == 1 && body.Operations[0] is (IReturnOperation or IExpressionStatementOperation)
            ? body.Operations[0]
                .ChildOperations
                .SelectMany(expression => new SmartWork(expression))
                .Select(work => work.Syntax.GetLocation())
            : new[] { context.OwningSymbol.AuthoredLocation(context.Options) };

    /// <summary>The name in the code, where the compiler calls the getter of a property get_Name.</summary>
    private static string AuthoredName(ISymbol member) =>
        member is IMethodSymbol { AssociatedSymbol: { } property } ? property.Name : member.Name;
}
