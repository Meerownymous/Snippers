using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>
/// Whether the null is compared with what a third-party API answers, or handed to one that takes null.
/// </summary>
public sealed class IsThirdPartyNull(IOperation given, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    given switch
    {
        // The compiler wraps the null in a conversion to the type it is needed as.
        { Parent: IConversionOperation conversion } =>
            new IsThirdPartyNull(conversion, compilation, options)
                .Holds(),
        { Parent: IConstantPatternOperation pattern } =>
            new MatchedValues(pattern)
                .Any(value => IsAnswered(value, compilation, options)),
        { Parent: ISingleValueCaseClauseOperation } =>
            new MatchedValues(given)
                .Any(value => IsAnswered(value, compilation, options)),
        { Parent: IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison } =>
            IsAnswered(
                ReferenceEquals(comparison.LeftOperand, given)
                    ? comparison.RightOperand
                    : comparison.LeftOperand,
                compilation,
                options
            ),
        { Parent: IArgumentOperation { Parameter: { } parameter } } =>
            // Equals(order, null) compares, and says nothing about where the order comes from.
            parameter.ContainingSymbol.Name is not ("Equals" or "ReferenceEquals")
            && IsThirdParty(parameter.ContainingSymbol, compilation, options)
            && TakesNull(parameter.OriginalDefinition.Type),
        { Parent: ISimpleAssignmentOperation { Target: IPropertyReferenceOperation target } } =>
            IsAnswered(target, compilation, options),
        _ => false
    }
)
{
    /// <summary>Whether a third-party member answers the value, and its signature says that null may come.</summary>
    private static bool IsAnswered(IOperation value, Compilation compilation, AnalyzerOptions options) =>
        value switch
        {
            IConversionOperation conversion => IsAnswered(conversion.Operand, compilation, options),
            IInvocationOperation call =>
                IsThirdParty(call.TargetMethod, compilation, options)
                && TakesNull(call.TargetMethod.OriginalDefinition.ReturnType),
            IPropertyReferenceOperation read =>
                IsThirdParty(read.Property, compilation, options)
                && TakesNull(read.Property.OriginalDefinition.Type),
            IFieldReferenceOperation read =>
                IsThirdParty(read.Field, compilation, options)
                && TakesNull(read.Field.OriginalDefinition.Type),
            IAwaitOperation { Operation: IInvocationOperation call } =>
                IsThirdParty(call.TargetMethod, compilation, options)
                && call.TargetMethod.OriginalDefinition.ReturnType is INamedTypeSymbol { TypeArguments.Length: 1 } task
                && TakesNull(task.TypeArguments[0]),
            _ => false
        };

    private static bool IsThirdParty(ISymbol member, Compilation compilation, AnalyzerOptions options) =>
        !new IsOfTheCode(member.ContainingAssembly, compilation, options)
            .Holds();

    /// <summary>Whether the symbol is written with a question mark and is no generic parameter.</summary>
    // A null of a type parameter comes from the code itself, as with FirstOrDefault on its own list.
    private static bool TakesNull(ITypeSymbol symbol) =>
        symbol is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            ? nullable.TypeArguments[0].TypeKind != TypeKind.TypeParameter
            : symbol.TypeKind != TypeKind.TypeParameter && symbol.NullableAnnotation == NullableAnnotation.Annotated;
}
