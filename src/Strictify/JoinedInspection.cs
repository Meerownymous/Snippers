using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Several inspections as one.</summary>
public sealed class JoinedInspection(params IInspection[] inspections) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding)
    {
        foreach (var inspection in inspections)
            inspection.Begin(analysis, finding);
    }
}
