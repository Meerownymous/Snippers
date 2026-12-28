using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>A rule that reports a condition that is nothing but a bool the object was built with.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BehaviourBoolRule() : RuleEnvelope(
    "SNIP1031_BehaviourBool",
    "A bool that picks behaviour is two classes",
    "'{0}' picks what the object does. Make each case a class of its own, and let the caller build the one it wants.",
    DiagnosticSeverity.Warning,
    new OperationInspection<IConditionalOperation>(
        Report,
        OperationKind.Conditional
    )
)
{
    private static void Report(OperationAnalysisContext context, IConditionalOperation choice, DiagnosticDescriptor descriptor)
    {
        foreach (var name in
            HeldNames(
                Affirmed(choice.Condition)
            )
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, choice.Condition.Syntax.GetLocation(), name)
            );
    }

    private static IOperation Affirmed(IOperation condition) =>
        condition switch
        {
            IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation => Affirmed(negation.Operand),
            IParenthesizedOperation group => Affirmed(group.Operand),
            _ => condition
        };

    private static IEnumerable<string> HeldNames(IOperation condition) =>
        condition switch
        {
            IParameterReferenceOperation
            {
                Parameter:
                {
                    Type.SpecialType: SpecialType.System_Boolean,
                    ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType.IsRecord: false }
                } parameter
            } => new[] { parameter.Name },
            IFieldReferenceOperation
            {
                Instance: IInstanceReferenceOperation,
                Field: { IsReadOnly: true, Type.SpecialType: SpecialType.System_Boolean, ContainingType.IsScriptClass: false } field
            } => new[] { field.Name },
            _ => Enumerable.Empty<string>()
        };
}
