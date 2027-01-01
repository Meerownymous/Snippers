using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate.Testing;

/// <summary>Ids reported when code is compiled with one rule, including compiler errors.</summary>
public sealed class ReportedIds(
    DiagnosticAnalyzer rule,
    IEnumerable<SyntaxTree> files,
    string editorConfig = "",
    params MetadataReference[] projects
) : IEnumerable<string>
{
    public ReportedIds(DiagnosticAnalyzer rule, string snippet, string editorConfig = "")
        : this(
            rule,
            [
                CSharpSyntaxTree.ParseText(snippet, path: "Snippet.cs")
            ],
            editorConfig
        )
    { }

    public IEnumerator<string> GetEnumerator() =>
        new ReportedDiagnostics(rule, files, editorConfig, projects)
            .Select(diagnostic => diagnostic.Id)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
