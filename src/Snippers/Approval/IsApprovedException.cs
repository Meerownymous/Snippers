using System;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Approval;

/// <summary>Whether a file snippers.exceptions names the rule for this one file, with a reason.</summary>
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
                        ApprovesWithReason(
                            line,
                            id,
                            WithForwardSlashes(path),
                            Folder(list)
                        )
                    )
            )
    )
{
    private const string FILE_NAME = "snippers.exceptions";
    private const int COLUMN_COUNT = 3;

    private static bool ApprovesWithReason(string line, string id, string path, string folder) =>
        line.Trim()
            .Split(new[] { ' ', '\t' }, COLUMN_COUNT, StringSplitOptions.RemoveEmptyEntries) is { Length: COLUMN_COUNT } columns &&
        columns[0] == id &&
        folder + WithForwardSlashes(columns[1]) == path;

    private static string Folder(AdditionalText list) =>
        WithForwardSlashes(list.Path)
            .Substring(0, list.Path.Length - FILE_NAME.Length);

    private static string WithForwardSlashes(string path) => path.Replace('\\', '/');
}
