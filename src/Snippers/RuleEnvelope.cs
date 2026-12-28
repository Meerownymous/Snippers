using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers;

/// <summary>A rule with a page of its own, which leaves out generated code.</summary>
// Roslyn knows a rule by its base class alone, which has no interface.
#pragma warning disable SNIP4010_EnvelopeName
public abstract class RuleEnvelope(DiagnosticDescriptor descriptor, Action<AnalysisContext, DiagnosticDescriptor> registration)
    : DiagnosticAnalyzer
#pragma warning restore SNIP4010_EnvelopeName
{
    public RuleEnvelope(
        string id,
        string title,
        string message,
        DiagnosticSeverity harshSeverity,
        Action<AnalysisContext, DiagnosticDescriptor> registration,
        params string[] customTags
    ) : this(
        new DiagnosticDescriptor(
            id,
            title,
            message,
            "Snippers",
            harshSeverity,
            isEnabledByDefault: true,
            helpLinkUri: $"https://github.com/Meerownymous/Snippers/blob/main/docs/rules/{id}.md",
            customTags: customTags
        ),
        registration
    )
    { }

    /// <summary>A rule on what an inspection finds.</summary>
    public RuleEnvelope(string id, string title, string message, DiagnosticSeverity harshSeverity, IInspection inspection)
        : this(id, title, message, harshSeverity, inspection.Begin)
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        registration(context, descriptor);
    }
}
