using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>A rule that reports a field that is not readonly, and a primary constructor's parameter that a member writes.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MutableStateRule() : RuleEnvelope(
    "SNIP1030_MutableState",
    "Nothing changes after it is built",
    "'{0}' can change after the object is built. Make it readonly, and hand on a changed value in a new object.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new SymbolInspection<IFieldSymbol>(
            ReportField,
            SymbolKind.Field
        ),
        new OperationInspection<IOperation>(
            ReportWrites,
            OperationKind.SimpleAssignment,
            OperationKind.CompoundAssignment,
            OperationKind.CoalesceAssignment,
            OperationKind.DeconstructionAssignment,
            OperationKind.Increment,
            OperationKind.Decrement,
            OperationKind.Argument
        )
    )
)
{
    private static void ReportField(SymbolAnalysisContext context, IFieldSymbol field, DiagnosticDescriptor descriptor)
    {
        if (
            field is { IsReadOnly: false, IsConst: false, IsStatic: false, IsImplicitlyDeclared: false } &&
            field.ContainingType is
            {
                TypeKind: TypeKind.Class or TypeKind.Struct,
                IsScriptClass: false,
                IsRefLikeType: false
            } owner &&
            !new IsTestClass(owner)
                .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(field, context.Options)
                        .Value(),
                    field.Name
                )
            );
    }

    private static void ReportWrites(OperationAnalysisContext context, IOperation write, DiagnosticDescriptor descriptor)
    {
        foreach (var target in
            Targets(write)
                .OfType<IParameterReferenceOperation>()
                .Where(target => IsHeldByObject(target.Parameter, context.ContainingSymbol))
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, target.Syntax.GetLocation(), target.Parameter.Name)
            );
    }

    private static IEnumerable<IOperation> Targets(IOperation write) =>
        write switch
        {
            IDeconstructionAssignmentOperation { Target: ITupleOperation tuple } => tuple.Elements,
            IAssignmentOperation assignment => new[] { assignment.Target },
            IIncrementOrDecrementOperation step => new[] { step.Target },
            IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => new[] { argument.Value },
            _ => Enumerable.Empty<IOperation>()
        };

    private static bool IsHeldByObject(IParameterSymbol parameter, ISymbol writer) =>
        parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor } constructor &&
        !SymbolEqualityComparer.Default.Equals(constructor, writer);
}
