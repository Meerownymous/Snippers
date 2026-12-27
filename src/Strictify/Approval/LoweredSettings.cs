using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Approval;

/// <summary>What sets a rule below error for a file, a folder or the project, one sentence for each setting.</summary>
public sealed class LoweredSettings(Compilation compilation, AnalyzerOptions options, CancellationToken token) : IEnumerable<string>
{
    private const string RULE_GROUPS = "12345";

    public IEnumerator<string> GetEnumerator() =>
        OfTheProject()
            .Concat(OfOneRule())
            .Concat(OfManyRules())
            .Distinct()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<string> OfTheProject() =>
        compilation.Options.SpecificDiagnosticOptions
            .Where(option => option.Key.StartsWith("STRICT", StringComparison.OrdinalIgnoreCase) && IsLowered(option.Value))
            .Select(option => $"The project sets {option.Key} below error, as NoWarn does.");

    private IEnumerable<string> OfOneRule() =>
        compilation.Options.SyntaxTreeOptionsProvider is { } provider
            ? RuleIds()
                .Where(id => IsLoweredForAllFiles(provider, id) || compilation.SyntaxTrees.Any(file => IsLoweredForFile(provider, file, id)))
                .Select(id => $"An .editorconfig or a .globalconfig sets {id} below error.")
            : Array.Empty<string>();

    private IEnumerable<string> OfManyRules() =>
        compilation.SyntaxTrees
            .Select(options.AnalyzerConfigOptionsProvider.GetOptions)
            .SelectMany(ofFile =>
                new[]
                {
                    OfKey(ofFile, "dotnet_analyzer_diagnostic.category-Strictify.severity", "error"),
                    OfKey(ofFile, "dotnet_analyzer_diagnostic.severity", "error"),
                    // The rules leave out a file that is called generated.
                    OfKey(ofFile, "generated_code", "false")
                }
            ).Where(setting => setting.Length > 0);

    private bool IsLoweredForAllFiles(SyntaxTreeOptionsProvider provider, string id) =>
        provider.TryGetGlobalDiagnosticValue(id, token, out var severity) && IsLowered(severity);

    private bool IsLoweredForFile(SyntaxTreeOptionsProvider provider, SyntaxTree file, string id) =>
        provider.TryGetDiagnosticValue(file, id, token, out var severity) && IsLowered(severity);

    /// <summary>The setting of the key, or an empty text where it has the one value that lowers nothing.</summary>
    private static string OfKey(AnalyzerConfigOptions options, string key, string harmlessValue) =>
        options.TryGetValue(key, out var value) && !value.Equals(harmlessValue, StringComparison.OrdinalIgnoreCase)
            ? $"The key {key} sets the rules below error."
            : string.Empty;

    private static bool IsLowered(ReportDiagnostic severity) =>
        severity is ReportDiagnostic.Suppress or ReportDiagnostic.Hidden or ReportDiagnostic.Info or ReportDiagnostic.Warn;

    /// <summary>Every id that a rule may have, for the compiler gives a severity by its id alone.</summary>
    private static IEnumerable<string> RuleIds() =>
        RULE_GROUPS.SelectMany(group =>
            Enumerable.Range(1, 99)
                .Select(number => $"STRICT{group}{number:000}")
        );
}
