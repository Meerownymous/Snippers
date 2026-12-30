using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>
/// Whether the null is compared with the result of a third-party API, or passed to one that accepts null.
/// </summary>
public sealed class IsThirdPartyNull(IOperation given, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    given switch
    {
        { Parent: IConversionOperation conversion } =>
            new IsThirdPartyNull(conversion, compilation, options)
                .Holds(),
        { Parent: IConstantPatternOperation pattern } =>
            new MatchedValues(pattern)
                .Any(value => MayAnswerNull(value, compilation, options)),
        { Parent: ISingleValueCaseClauseOperation } =>
            new MatchedValues(given)
                .Any(value => MayAnswerNull(value, compilation, options)),
        { Parent: IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison } =>
            MayAnswerNull(
                ReferenceEquals(comparison.LeftOperand, given)
                    ? comparison.RightOperand
                    : comparison.LeftOperand,
                compilation,
                options
            ),
        { Parent: IArgumentOperation { Parameter: { } parameter } } =>
            parameter.ContainingSymbol.Name is not ("Equals" or "ReferenceEquals")
            && IsThirdParty(parameter.ContainingSymbol, compilation, options)
            && IsDeclaredNullable(parameter.OriginalDefinition.Type),
        { Parent: ISimpleAssignmentOperation { Target: IPropertyReferenceOperation target } } =>
            MayAnswerNull(target, compilation, options),
        _ => false
    }
)
{
    private static bool MayAnswerNull(IOperation value, Compilation compilation, AnalyzerOptions options) =>
        value switch
        {
            IConversionOperation conversion => MayAnswerNull(conversion.Operand, compilation, options),
            IInvocationOperation call =>
                IsThirdParty(call.TargetMethod, compilation, options)
                && IsDeclaredNullable(call.TargetMethod.OriginalDefinition.ReturnType),
            IPropertyReferenceOperation read =>
                IsThirdParty(read.Property, compilation, options)
                && IsDeclaredNullable(read.Property.OriginalDefinition.Type),
            IFieldReferenceOperation read =>
                IsThirdParty(read.Field, compilation, options)
                && IsDeclaredNullable(read.Field.OriginalDefinition.Type),
            IAwaitOperation { Operation: IInvocationOperation call } =>
                IsThirdParty(call.TargetMethod, compilation, options)
                && call.TargetMethod.OriginalDefinition.ReturnType is INamedTypeSymbol { TypeArguments.Length: 1 } task
                && IsDeclaredNullable(task.TypeArguments[0]),
            _ => false
        };

    private static bool IsThirdParty(ISymbol member, Compilation compilation, AnalyzerOptions options) =>
        !new IsOfTheCode(member.ContainingAssembly, compilation, options)
            .Holds();

    private static bool IsDeclaredNullable(ITypeSymbol symbol) =>
        symbol is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            ? nullable.TypeArguments[0].TypeKind != TypeKind.TypeParameter
            : symbol.TypeKind != TypeKind.TypeParameter && symbol.NullableAnnotation == NullableAnnotation.Annotated;
}
