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
        // The compiler of these rules has no operation for a collection expression yet.
        part.Syntax is CollectionExpressionSyntax;
}
