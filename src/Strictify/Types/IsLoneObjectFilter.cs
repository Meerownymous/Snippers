using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>Whether the call asks one object for its type, through OfType or Cast on a collection of it alone.</summary>
// A filter for the type that the object is declared with only leaves null out.
public sealed class IsLoneObjectFilter(IInvocationOperation call, Compilation compilation) : FactEnvelope(() =>
    call.TargetMethod is { Name: "OfType" or "Cast", TypeArguments: { Length: 1 } asked, ContainingType: var holder } &&
    holder.ToDisplayString() == "System.Linq.Enumerable" &&
    LoneObject(call.Arguments[0].Value.Syntax) is { } lone &&
    call.SemanticModel is { } model &&
    model.GetTypeInfo(lone).Type is { } declared &&
    !compilation.ClassifyCommonConversion(declared, asked[0]).IsImplicit
)
{
    /// <summary>The one element of a collection written in place, or null.</summary>
    private static ExpressionSyntax? LoneObject(SyntaxNode collection) =>
        collection switch
        {
            ParenthesizedExpressionSyntax wrapped => LoneObject(wrapped.Expression),
            CastExpressionSyntax typed => LoneObject(typed.Expression),
            CollectionExpressionSyntax { Elements: { Count: 1 } listed } when listed[0] is ExpressionElementSyntax element =>
                element.Expression,
            ImplicitArrayCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values[0],
            ArrayCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values[0],
            BaseObjectCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values[0],
            _ => null
        };
}
