using System.Collections;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Tests.Approval;

/// <summary>Ids reported for a snippet in a project that uses Harsh.</summary>
public sealed class HarshReportedIds(DiagnosticAnalyzer rule, string snippet, string editorConfig = "") : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReportedIds(
            rule,
            snippet,
            $"build_property.SnippersPackageName = Snippers.Harsh\n{editorConfig}"
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
