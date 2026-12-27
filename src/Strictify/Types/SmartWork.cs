using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>What an expression does beyond building objects and making one call.</summary>
public sealed class SmartWork(IOperation expression) : IEnumerable<IOperation>
{
    public IEnumerator<IOperation> GetEnumerator() =>
        (
            expression is IInvocationOperation { Instance: { } receiver } call
                ? CallWork(receiver, call.Arguments)
                : Work(expression)
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<IOperation> Work(IOperation part) =>
        IsHandedOn(part)
            ? Enumerable.Empty<IOperation>()
            : part is IInvocationOperation { TargetMethod.IsExtensionMethod: true } call
                ? CallWork(call.Arguments[0].Value, call.Arguments.Skip(1))
                : IsBuilt(part)
                    ? Handed(part)
                        .SelectMany(Work)
                    : new[] { part };

    private static IEnumerable<IOperation> CallWork(IOperation receiver, IEnumerable<IArgumentOperation> arguments) =>
        ReceiverWork(receiver)
            .Concat(
                arguments.SelectMany(Work)
            );

    /// <summary>The work in what a call is made on, where another call is work too.</summary>
    private static IEnumerable<IOperation> ReceiverWork(IOperation receiver) =>
        receiver is IConversionOperation conversion
            ? ReceiverWork(conversion.Operand)
            : receiver is IInvocationOperation
                ? new[] { receiver }
                : Work(receiver);

    /// <summary>Whether the part is there already, or is a function that runs later.</summary>
    private static bool IsHandedOn(IOperation part) =>
        part.ConstantValue.HasValue ||
        part is IParameterReferenceOperation or IDefaultValueOperation or ITypeOfOperation or IAnonymousFunctionOperation
            or IMemberReferenceOperation { Instance: null };

    /// <summary>Whether the part only puts others together.</summary>
    private static bool IsBuilt(IOperation part) =>
        part is IObjectCreationOperation or IObjectOrCollectionInitializerOperation or ISimpleAssignmentOperation
            or IArgumentOperation or IConversionOperation or IDelegateCreationOperation or IMethodReferenceOperation
            or IArrayCreationOperation or IArrayInitializerOperation or ITupleOperation ||
        // The compiler of these rules has no operation for a collection expression yet.
        part.Syntax is CollectionExpressionSyntax;

    private static IEnumerable<IOperation> Handed(IOperation part) =>
        part is ISimpleAssignmentOperation assignment
            ? new[] { assignment.Value }
            : part.ChildOperations;
}
