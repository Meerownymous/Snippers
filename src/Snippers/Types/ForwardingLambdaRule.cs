using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Rule that reports a class that gives its envelope only a call of one private method.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ForwardingLambdaRule() : RuleEnvelope(
    "SNIP1039_ForwardingLambda",
    "The lambda of an envelope contains the main logic",
    "The main logic is in '{0}'. Move it into the lambda of the envelope, and keep private methods for parts of the work.",
    DiagnosticSeverity.Error,
    new OperationInspection<IDelegateCreationOperation>(
        Report,
        OperationKind.DelegateCreation
    )
)
{
    private static void Report(OperationAnalysisContext context, IDelegateCreationOperation function, DiagnosticDescriptor descriptor)
    {
        if (context.ContainingSymbol.ContainingType is { } owner && IsOnlyEnvelopeFunction(function, owner))
            foreach (var method in
                CalledMethods(function)
                    .Where(method =>
                        SymbolEqualityComparer.Default.Equals(method.ContainingType, owner) &&
                        new IsInlineable(method, context.Compilation)
                            .Holds()
                    )
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        function.Syntax.GetLocation(),
                        method.Name
                    )
                );
    }

    private static bool IsOnlyEnvelopeFunction(IDelegateCreationOperation function, INamedTypeSymbol owner) =>
        function.Parent is IArgumentOperation
        {
            Parent: IInvocationOperation { TargetMethod: { MethodKind: MethodKind.Constructor, ContainingType: { } parent } } constructor
        } &&
        constructor.Arguments.Count(argument => IsOwnFunction(argument.Value, owner)) == 1 &&
        SymbolEqualityComparer.Default.Equals(parent, owner.BaseType) &&
        parent.Name.EndsWith("Envelope", StringComparison.Ordinal);

    private static bool IsOwnFunction(IOperation value, INamedTypeSymbol owner) =>
        value is IDelegateCreationOperation { Target: { } target } &&
        (
            target is IAnonymousFunctionOperation ||
            target is IMethodReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Method.ContainingType, owner)
        );

    private static IEnumerable<IMethodSymbol> CalledMethods(IDelegateCreationOperation function) =>
        function.Target switch
        {
            IMethodReferenceOperation reference => [reference.Method],
            IAnonymousFunctionOperation lambda when Unwrapped(lambda.Body) is IInvocationOperation call && call.Arguments.All(IsPassedOn) =>
                [call.TargetMethod],
            _ => []
        };

    private static IOperation Unwrapped(IOperation step) =>
        step switch
        {
            IBlockOperation body when body.Operations.Count(ActsOrReturnsValue) == 1 => Unwrapped(body.Operations[0]),
            IReturnOperation { ReturnedValue: { } returned } => Unwrapped(returned),
            IExpressionStatementOperation statement => Unwrapped(statement.Operation),
            IConversionOperation { IsImplicit: true } conversion => Unwrapped(conversion.Operand),
            IAwaitOperation { Operation: IInvocationOperation { TargetMethod.Name: "ConfigureAwait", Instance: { } awaited } } => Unwrapped(awaited),
            IAwaitOperation pause => Unwrapped(pause.Operation),
            _ => step
        };

    private static bool ActsOrReturnsValue(IOperation step) => step is not IReturnOperation { ReturnedValue: not { } };

    private static bool IsPassedOn(IArgumentOperation argument) =>
        argument.Descendants()
            .All(part =>
                part.IsImplicit ||
                part is IParameterReferenceOperation or IMemberReferenceOperation or ILiteralOperation or IDefaultValueOperation
            );
}
