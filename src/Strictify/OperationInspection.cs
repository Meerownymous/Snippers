using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>An inspection of each operation of the given kinds.</summary>
public sealed class OperationInspection<TOperation>(Action<OperationAnalysisContext, TOperation, DiagnosticDescriptor> report, params OperationKind[] kinds) : IInspection
    where TOperation : IOperation
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterOperationAction(
            // Roslyn hands over each operation as its base interface, and the kind tells its class.
            context => report(context, (TOperation)context.Operation, finding),
            kinds
        );
}
