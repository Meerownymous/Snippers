using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Rule that reports a library call such as FirstOrDefault without a named missing case.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OrDefaultRule() : RuleEnvelope(
    "SNIP1035_OrDefault",
    "A search names its missing case",
    "'{0}' returns null or an empty value if it finds nothing. Model the code so that no null occurs and no 'if' checks for it. For example, loop over 'Take(1)' if nobody needs to know, or return a OneOf with the missing case as its default, as in 'FirstOrDefault(new NotFound())'.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new OperationInspection<IInvocationOperation>(
            (call, operation, descriptor) => Report(call, operation.TargetMethod, operation.Arguments, descriptor),
            OperationKind.Invocation
        ),
        new OperationInspection<IMethodReferenceOperation>(
            (reference, operation, descriptor) => Report(reference, operation.Method, ImmutableArray<IArgumentOperation>.Empty, descriptor),
            OperationKind.MethodReference
        )
    )
)
{
    private static void Report(
        OperationAnalysisContext context,
        IMethodSymbol method,
        ImmutableArray<IArgumentOperation> arguments,
        DiagnosticDescriptor descriptor
    )
    {
        if (FallsBackToDefault(method)
            && (!HasDefaultParameter(method) || arguments.Any(IsBareDefault))
            && !new IsOfTheCode(method.ContainingAssembly, context.Compilation, context.Options)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Operation.Syntax.GetLocation(),
                    method.Name
                )
            );
    }

    private static bool FallsBackToDefault(IMethodSymbol method) =>
        (method.Name.EndsWith("OrDefault", StringComparison.Ordinal) || method.Name.EndsWith("OrDefaultAsync", StringComparison.Ordinal))
        && method.ContainingType.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T;

    private static bool HasDefaultParameter(IMethodSymbol method) =>
        method.Parameters.Any(parameter => parameter.Name == "defaultValue");

    private static bool IsBareDefault(IArgumentOperation argument) =>
        argument is { Parameter.Name: "defaultValue" }
        && new Unconverted(argument.Value)
            .Value() is IDefaultValueOperation;
}
