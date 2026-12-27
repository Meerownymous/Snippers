using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Approval;

/// <summary>A rule that reports whoever switches a rule off without approval, or for more than one file.</summary>
// Tolerant leaves the severities to the project, so the rule is silent there.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ApprovedExceptionRule() : RuleEnvelope(
    new DiagnosticDescriptor(
        "STRICT1026",
        "An exception to a rule is approved",
        "{0} Follow the rule. An exception holds for one file, and the maintainer approves it in strictify.exceptions.",
        "Strictify",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1026.md",
        // No pragma, no .editorconfig and no NoWarn switches this one off.
        customTags: WellKnownDiagnosticTags.NotConfigurable
    ),
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        {
            if (IsHarsh(start.Options))
            {
                start.RegisterSyntaxTreeAction(file => ReportPragmas(file, descriptor));
                start.RegisterSyntaxNodeAction(attribute => ReportAttribute(attribute, descriptor), SyntaxKind.Attribute);
                start.RegisterCompilationEndAction(end => ReportSettings(end, descriptor));
            }
        }
    )
)
{
    private const string GROUPS = "12345";

    // Strictify.targets names the package that the project takes.
    private static bool IsHarsh(AnalyzerOptions options) =>
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GlobalOptions,
            "build_property.StrictifyPackageName"
        ).Contains("Strictify.Harsh");

    private static void ReportPragmas(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (
            var pragma in context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes(descendIntoTrivia: true)
                .OfType<PragmaWarningDirectiveTriviaSyntax>()
                .Where(pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword))
        )
            foreach (
                var name in SwitchedOff(pragma)
                    .Where(id => !new IsApproved(id, context.Tree.FilePath, context.Options, context.CancellationToken).Holds())
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, pragma.GetLocation(), $"A pragma switches off {name} here.")
                );
    }

    /// <summary>The rules that the pragma names, or all of them where it names no code.</summary>
    private static IEnumerable<string> SwitchedOff(PragmaWarningDirectiveTriviaSyntax pragma) =>
        pragma.ErrorCodes.Count == 0
            ? new[] { "every rule" }
            : pragma.ErrorCodes
                .Select(code => $"{code}")
                .Where(IsRule);

    private static void ReportAttribute(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (
            context.Node is AttributeSyntax { ArgumentList.Arguments: { Count: > 1 } arguments } attribute &&
            $"{attribute.Name}".Contains("SuppressMessage") &&
            context.SemanticModel.GetConstantValue(arguments[1].Expression, context.CancellationToken).Value is string id &&
            IsRule(id)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, attribute.GetLocation(), $"An attribute switches off {id}.")
            );
    }

    private static void ReportSettings(CompilationAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (
            var setting in ProjectSettings(context.Compilation.Options)
                .Concat(FileSettings(context))
                .Concat(SharedSettings(context))
                .Distinct()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, Location.None, setting)
            );
    }

    /// <summary>What NoWarn and the like lower.</summary>
    private static IEnumerable<string> ProjectSettings(CompilationOptions options) =>
        options.SpecificDiagnosticOptions
            .Where(option => IsRule(option.Key) && IsLowered(option.Value))
            .Select(option => $"The project switches off {option.Key}, as NoWarn does.");

    /// <summary>What a line for a single rule lowers.</summary>
    private static IEnumerable<string> FileSettings(CompilationAnalysisContext context) =>
        context.Compilation.Options.SyntaxTreeOptionsProvider is { } provider
            ? Ids()
                .Where(id =>
                    IsLoweredForAll(provider, id, context.CancellationToken) ||
                    context.Compilation.SyntaxTrees.Any(file => IsLoweredFor(provider, file, id, context.CancellationToken))
                ).Select(id => $"An .editorconfig or a .globalconfig lowers {id}.")
            : Array.Empty<string>();

    private static bool IsLoweredForAll(SyntaxTreeOptionsProvider provider, string id, CancellationToken token) =>
        provider.TryGetGlobalDiagnosticValue(id, token, out var severity) && IsLowered(severity);

    private static bool IsLoweredFor(SyntaxTreeOptionsProvider provider, SyntaxTree file, string id, CancellationToken token) =>
        provider.TryGetDiagnosticValue(file, id, token, out var severity) && IsLowered(severity);

    /// <summary>What a key for many rules lowers, or for a whole file.</summary>
    private static IEnumerable<string> SharedSettings(CompilationAnalysisContext context) =>
        context.Compilation.SyntaxTrees
            .Select(context.Options.AnalyzerConfigOptionsProvider.GetOptions)
            .SelectMany(options =>
                new[]
                {
                    Lowering(options, "dotnet_analyzer_diagnostic.category-Strictify.severity", "error"),
                    Lowering(options, "dotnet_analyzer_diagnostic.severity", "error"),
                    // The rules leave out a file that is called generated.
                    Lowering(options, "generated_code", "false")
                }
            ).Where(setting => setting.Length > 0);

    private static string Lowering(AnalyzerConfigOptions options, string key, string harmless) =>
        options.TryGetValue(key, out var value) && !value.Equals(harmless, StringComparison.OrdinalIgnoreCase)
            ? $"The key {key} lowers the rules."
            : string.Empty;

    private static bool IsLowered(ReportDiagnostic severity) =>
        severity is ReportDiagnostic.Suppress or ReportDiagnostic.Hidden or ReportDiagnostic.Info or ReportDiagnostic.Warn;

    /// <summary>Every id a rule may have, for the compiler asks for a severity by its id alone.</summary>
    private static IEnumerable<string> Ids() =>
        GROUPS.SelectMany(group =>
            Enumerable.Range(1, 99)
                .Select(number => $"STRICT{group}{number:000}")
        );

    private static bool IsRule(string id) => id.StartsWith("STRICT", StringComparison.OrdinalIgnoreCase);
}
