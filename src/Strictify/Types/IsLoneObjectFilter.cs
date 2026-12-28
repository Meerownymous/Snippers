using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>Whether the call asks one object for its class, through OfType or Cast on a collection of it alone.</summary>
// A filter for the type that the object is declared with only leaves null out.
public sealed class IsLoneObjectFilter(IInvocationOperation call, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    call.TargetMethod is { Name: "OfType" or "Cast", TypeArguments: { Length: 1 } asked, ContainingType: var holder } &&
    holder.ToDisplayString() == "System.Linq.Enumerable" &&
    call.SemanticModel is { } model &&
    LoneObjects(call.Arguments[0].Value.Syntax)
        .Any(lone =>
            model.GetTypeInfo(lone).Type is { } declared &&
            !compilation.ClassifyCommonConversion(declared, asked[0]).IsImplicit &&
            !new IsForeignQuestion(declared, asked[0], compilation, options)
                .Holds()
        )
)
{
    /// <summary>The one element of a collection written in place, or none.</summary>
    private static IEnumerable<ExpressionSyntax> LoneObjects(SyntaxNode collection) =>
        collection switch
        {
            ParenthesizedExpressionSyntax wrapped => LoneObjects(wrapped.Expression),
            CastExpressionSyntax typed => LoneObjects(typed.Expression),
            CollectionExpressionSyntax { Elements: { Count: 1 } listed } => listed.OfType<ExpressionElementSyntax>()
                .Select(element => element.Expression),
            ImplicitArrayCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values,
            ArrayCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values,
            BaseObjectCreationExpressionSyntax { Initializer.Expressions: { Count: 1 } values } => values,
            _ => Enumerable.Empty<ExpressionSyntax>()
        };
}
