using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate.Testing;

/// <summary>Everything reported when code is compiled with the rules, including compiler errors.</summary>
public sealed class ReportedDiagnostics(
    ImmutableArray<DiagnosticAnalyzer> rules,
    IEnumerable<SyntaxTree> files,
    string editorConfig = "",
    params MetadataReference[] projects
) : IEnumerable<Diagnostic>
{
    private const string THROWN_RULE = "AD0001";

    public ReportedDiagnostics(
        DiagnosticAnalyzer rule,
        IEnumerable<SyntaxTree> files,
        string editorConfig = "",
        params MetadataReference[] projects
    ) : this(
        [rule],
        files,
        editorConfig,
        projects
    )
    { }

    public ReportedDiagnostics(DiagnosticAnalyzer rule, string snippet, string editorConfig = "")
        : this(
            rule,
            [
                CSharpSyntaxTree.ParseText(snippet, path: "Snippet.cs")
            ],
            editorConfig
        )
    { }

    public IEnumerator<Diagnostic> GetEnumerator() =>
        CSharpCompilation.Create(
            "Snippet",
            files,
            new PlatformReferences()
                .Concat(projects),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        ).WithAnalyzers(
            rules,
            new AnalyzerOptions(
                [],
                new EditorConfigOptions(editorConfig)
            )
        ).GetAllDiagnosticsAsync()
            .GetAwaiter()
            .GetResult()
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error ||
                diagnostic.Id == THROWN_RULE ||
                rules.SelectMany(rule => rule.SupportedDiagnostics)
                    .Any(known => known.Id == diagnostic.Id)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
