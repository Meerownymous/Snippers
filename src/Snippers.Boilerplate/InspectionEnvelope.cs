using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate;

/// <summary>Inspection that begins with the given function.</summary>
public abstract class InspectionEnvelope(Action<AnalysisContext, DiagnosticDescriptor> begin) : IInspection
{
    public InspectionEnvelope(IInspection inner) : this(inner.Begin) { }

    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) => begin(analysis, finding);
}
