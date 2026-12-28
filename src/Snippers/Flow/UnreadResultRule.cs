using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Flow;

/// <summary>A rule that reports a private method whose result none of its callers reads.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnreadResultRule() : RuleEnvelope(
    "SNIP3003_UnreadResult",
    "A method whose result nobody reads gives back none",
    "No caller reads what '{0}' gives back. Let it give back nothing.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        {
            var calledMethods = new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default);
            start.RegisterOperationAction(
                call => NoteCall(call.Operation, calledMethods),
                OperationKind.Invocation,
                OperationKind.MethodReference
            );
            start.RegisterCompilationEndAction(end => Report(end, calledMethods, descriptor));
        }
    ),
    WellKnownDiagnosticTags.CompilationEnd
)
{
    private static void NoteCall(IOperation operation, ConcurrentDictionary<ISymbol, bool> calledMethods)
    {
        foreach (
            var method in
                CalledMethods(operation)
                    .Where(GivesBackResult)
        )
            calledMethods.AddOrUpdate(
                method.OriginalDefinition,
                IsRead(operation),
                (_, known) => known || IsRead(operation)
            );
    }

    private static IEnumerable<IMethodSymbol> CalledMethods(IOperation operation) =>
        operation switch
        {
            IInvocationOperation invocation => new[] { invocation.TargetMethod },
            IMethodReferenceOperation reference => new[] { reference.Method },
            _ => Enumerable.Empty<IMethodSymbol>()
        };

    private static bool GivesBackResult(IMethodSymbol method) =>
        method is
        {
            DeclaredAccessibility: Accessibility.Private,
            MethodKind: MethodKind.Ordinary,
            ReturnsVoid: false,
            ContainingType.IsScriptClass: false
        } &&
        !IsBareTask(method.ReturnType);

    private static bool IsRead(IOperation value) =>
        value.Parent switch
        {
            IExpressionStatementOperation => false,
            ISimpleAssignmentOperation { Target: IDiscardOperation } => false,
            IConversionOperation { Type: { } target } when IsBareTask(target) => false,
            IAwaitOperation or IConversionOperation or IConditionalAccessOperation => IsRead(value.Parent),
            _ => true
        };

    private static bool IsBareTask(ITypeSymbol symbol) =>
        symbol is INamedTypeSymbol { IsGenericType: false, Name: "Task" or "ValueTask" };

    private static void Report(
        CompilationAnalysisContext context, ConcurrentDictionary<ISymbol, bool> calledMethods, DiagnosticDescriptor descriptor
    )
    {
        foreach (var called in calledMethods.Where(called => !called.Value))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(called.Key, context.Options)
                        .Value(),
                    called.Key.Name
                )
            );
    }
}
