using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate;

/// <summary>Rule that has its own documentation page and skips generated code.</summary>
// Roslyn only recognizes a rule by its base class, which has no interface.
#pragma warning disable SNIP4010_EnvelopeName
public abstract class RuleEnvelope(DiagnosticDescriptor descriptor, Action<AnalysisContext, DiagnosticDescriptor> registration)
    : DiagnosticAnalyzer
#pragma warning restore SNIP4010_EnvelopeName
{
    public RuleEnvelope(
        string id,
        string title,
        string message,
        DiagnosticSeverity severity,
        Action<AnalysisContext, DiagnosticDescriptor> registration,
        params string[] customTags
    ) : this(
        new PagedDescriptor(id, title, message, severity, customTags)
            .Value(),
        registration
    )
    { }

    /// <summary>Rule that reports what an inspection finds.</summary>
    public RuleEnvelope(string id, string title, string message, DiagnosticSeverity severity, IInspection inspection)
        : this(id, title, message, severity, inspection.Begin)
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        registration(context, descriptor);
    }
}
