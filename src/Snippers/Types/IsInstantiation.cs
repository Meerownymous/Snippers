using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Whether the expression creates a new object only from values that already exist.</summary>
public sealed class IsInstantiation(IOperation expression) : FactEnvelope(
    () =>
        expression is IObjectCreationOperation && IsMade(expression)
)
{
    private const OperationKind COLLECTION_EXPRESSION =
        (OperationKind)127;

    private static bool IsMade(IOperation part) =>
        IsThere(part) || (OnlyCombinesParts(part) && part.ChildOperations.All(IsMade));

    private static bool IsThere(IOperation part) =>
        part.ConstantValue.HasValue ||
        part is IParameterReferenceOperation or IDefaultValueOperation or ITypeOfOperation
            or IMemberReferenceOperation { Instance: null } ||
        IsExtendedElement(part);

    private static bool IsExtendedElement(IOperation part) =>
        part is IFieldReferenceOperation
        {
            Field.ContainingType.IsTupleType: true,
            Instance: IParameterReferenceOperation extended
        } &&
        new IsExtendedParameter(extended.Parameter)
            .Holds();

    private static bool OnlyCombinesParts(IOperation part) =>
        part is IObjectCreationOperation or IArgumentOperation or IConversionOperation or IDelegateCreationOperation
            or IMethodReferenceOperation or IArrayCreationOperation or IArrayInitializerOperation or ITupleOperation ||
        part.Kind == COLLECTION_EXPRESSION ||
        part.Syntax is CollectionExpressionSyntax;
}
