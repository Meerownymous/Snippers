using System;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Approval;

/// <summary>Whether a file strictify.exceptions names the rule for this one file, with a reason.</summary>
public sealed class IsApprovedException(string id, string path, AnalyzerOptions options, CancellationToken token)
    : FactEnvelope(() =>
        options.AdditionalFiles
            .Where(list =>
                WithForwardSlashes(list.Path)
                    .EndsWith($"/{FILE_NAME}", StringComparison.Ordinal)
            ).Any(list =>
                $"{list.GetText(token)}"
                    .Split('\n')
                    .Any(line =>
                        Covers(
                            line,
                            id,
                            WithForwardSlashes(path),
                            Folder(list)
                        )
                    )
            )
    )
{
    private const string FILE_NAME = "strictify.exceptions";
    private const int COLUMN_COUNT = 3;

    /// <summary>Whether the line has the rule, the file and a reason, in this order.</summary>
    private static bool Covers(string line, string id, string path, string folder) =>
        line.Trim()
            .Split(new[] { ' ', '\t' }, COLUMN_COUNT, StringSplitOptions.RemoveEmptyEntries) is { Length: COLUMN_COUNT } columns &&
        columns[0] == id &&
        folder + WithForwardSlashes(columns[1]) == path;

    private static string Folder(AdditionalText list) =>
        WithForwardSlashes(list.Path)
            .Substring(0, list.Path.Length - FILE_NAME.Length);

    // Windows writes a path with backslashes.
    private static string WithForwardSlashes(string path) => path.Replace('\\', '/');
}
