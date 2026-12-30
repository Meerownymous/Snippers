using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers;

/// <summary>Inspection of every operation of the given kinds.</summary>
public sealed class OperationInspection<TOperation>(Action<OperationAnalysisContext, TOperation, DiagnosticDescriptor> report, params OperationKind[] kinds) : IInspection
    where TOperation : IOperation
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterOperationAction(
            // Roslyn passes each operation as its base interface, and the kind tells us its actual class.
#pragma warning disable SNIP1021_Cast
            context => report(context, (TOperation)context.Operation, finding),
#pragma warning restore SNIP1021_Cast
            kinds
        );
}
