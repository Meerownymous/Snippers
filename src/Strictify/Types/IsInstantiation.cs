using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>Whether the expression makes a new object of values that are there already.</summary>
public sealed class IsInstantiation(IOperation expression) : FactEnvelope(
    () =>
        expression is IObjectCreationOperation && IsMade(expression)
)
{
    /// <summary>The kind of a collection expression, and of the values handed to a `params` collection.</summary>
    private const OperationKind COLLECTION_EXPRESSION =
        // The compiler of these rules does not name that kind yet.
        (OperationKind)127;

    private static bool IsMade(IOperation part) =>
        IsThere(part) || (IsPutTogether(part) && part.ChildOperations.All(IsMade));

    private static bool IsThere(IOperation part) =>
        part.ConstantValue.HasValue ||
        part is IParameterReferenceOperation or IDefaultValueOperation or ITypeOfOperation
            or IMemberReferenceOperation { Instance: null };

    /// <summary>Whether the part puts others together, and does nothing by itself.</summary>
    private static bool IsPutTogether(IOperation part) =>
        part is IObjectCreationOperation or IArgumentOperation or IConversionOperation or IDelegateCreationOperation
            or IMethodReferenceOperation or IArrayCreationOperation or IArrayInitializerOperation or ITupleOperation ||
        part.Kind == COLLECTION_EXPRESSION ||
        // The compiler of the .NET 8 SDK has no kind for it.
        part.Syntax is CollectionExpressionSyntax;
}
