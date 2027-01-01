using Microsoft.CodeAnalysis;

namespace Snippers.Boilerplate;

/// <summary>Descriptor of a rule that has its own documentation page.</summary>
// The build writes CATEGORY and PAGE from the properties of the project.
public sealed partial class PagedDescriptor(
    string id,
    string title,
    string message,
    DiagnosticSeverity severity,
    params string[] customTags
) : ScalarEnvelope<DiagnosticDescriptor>(() =>
    new DiagnosticDescriptor(
        id,
        title,
        message,
        CATEGORY,
        severity,
        isEnabledByDefault: true,
        helpLinkUri: PAGE.Replace("{id}", id),
        customTags: customTags
    )
);
