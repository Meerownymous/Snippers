using System;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Approval;

/// <summary>Whether a file strictify.exceptions names the rule for this one file, with a reason.</summary>
public sealed class IsApproved(string id, string path, AnalyzerOptions options, CancellationToken token) : FactEnvelope(() =>
    options.AdditionalFiles
        .Where(list => WithSlashes(list.Path).EndsWith($"/{LIST}", StringComparison.Ordinal))
        .Any(list =>
            $"{list.GetText(token)}"
                .Split('\n')
                .Any(line => Names(line, id, WithSlashes(path), Folder(WithSlashes(list.Path))))
        )
)
{
    private const string LIST = "strictify.exceptions";
    private const int COLUMNS = 3;

    /// <summary>Whether the line has the rule, the file and a reason, in this order.</summary>
    private static bool Names(string line, string id, string path, string folder) =>
        line.Trim()
            .Split(new[] { ' ', '\t' }, COLUMNS, StringSplitOptions.RemoveEmptyEntries) is { Length: COLUMNS } columns &&
        columns[0] == id &&
        folder + columns[1] == path &&
        columns[2].Trim().Length > 0;

    private static string Folder(string list) => list.Substring(0, list.Length - LIST.Length);

    // Windows writes a path with backslashes.
    private static string WithSlashes(string path) => path.Replace('\\', '/');
}
