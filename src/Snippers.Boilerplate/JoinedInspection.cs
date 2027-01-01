using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate;

/// <summary>Several inspections combined into one.</summary>
public sealed class JoinedInspection(params IInspection[] inspections) : InspectionEnvelope((analysis, finding) =>
{
    foreach (var inspection in inspections)
        inspection.Begin(analysis, finding);
});
