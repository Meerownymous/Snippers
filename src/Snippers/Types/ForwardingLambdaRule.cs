using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Rule that reports a lambda that a class passes to its envelope only to call one private method.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ForwardingLambdaRule() : RuleEnvelope(
    "SNIP1039_ForwardingLambda",
    "The lambda of an envelope contains the main logic",
    "This lambda only calls '{0}'. Move the body of '{0}' into the lambda, and keep private methods for parts of the work.",
    DiagnosticSeverity.Error,
    new OperationInspection<IAnonymousFunctionOperation>(
        Report,
        OperationKind.AnonymousFunction
    )
)
{
    private static void Report(OperationAnalysisContext context, IAnonymousFunctionOperation lambda, DiagnosticDescriptor descriptor)
    {
        if (
            IsForEnvelope(lambda, context.ContainingSymbol.ContainingType) &&
            Unwrapped(lambda.Body) is IInvocationOperation call &&
            call.Arguments.All(IsPassedOn) &&
            SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, context.ContainingSymbol.ContainingType) &&
            new IsInlineable(call.TargetMethod)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    lambda.Syntax.GetLocation(),
                    call.TargetMethod.Name
                )
            );
    }

    private static bool IsForEnvelope(IAnonymousFunctionOperation lambda, INamedTypeSymbol owner) =>
        lambda.Parent is IDelegateCreationOperation
        {
            Parent: IArgumentOperation
            {
                Parent: IInvocationOperation { TargetMethod: { MethodKind: MethodKind.Constructor, ContainingType: { } parent } } constructor
            }
        } &&
        constructor.Arguments.Count(IsLambda) == 1 &&
        SymbolEqualityComparer.Default.Equals(parent, owner.BaseType) &&
        parent.Name.EndsWith("Envelope", StringComparison.Ordinal);

    private static bool IsLambda(IArgumentOperation argument) =>
        argument.Value is IDelegateCreationOperation { Target: IAnonymousFunctionOperation };

    private static IOperation Unwrapped(IOperation step) =>
        step switch
        {
            IBlockOperation body when body.Operations.Count(ActsOrReturnsValue) == 1 => Unwrapped(body.Operations[0]),
            IReturnOperation { ReturnedValue: { } returned } => Unwrapped(returned),
            IExpressionStatementOperation statement => Unwrapped(statement.Operation),
            IConversionOperation { IsImplicit: true } conversion => Unwrapped(conversion.Operand),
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
