using System.Collections;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests.Approval;

/// <summary>The ids that a snippet compiles with in a project that takes Harsh.</summary>
public sealed class HarshReportedIds(DiagnosticAnalyzer rule, string snippet, string editorConfig = "") : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReportedIds(
            rule,
            snippet,
            $"build_property.StrictifyPackageName = Strictify.Harsh\n{editorConfig}"
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
