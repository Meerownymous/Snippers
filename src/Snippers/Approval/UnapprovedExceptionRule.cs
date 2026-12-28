using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Approval;

/// <summary>A rule that reports what switches a rule off without approval.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnapprovedExceptionRule() : RuleEnvelope(
    "SNIP1027_UnapprovedException",
    "An exception to a rule is approved",
    "{0} Follow the rule. An exception holds for one file, and the maintainer approves it in snippers.exceptions.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        {
            if (TakesHarsh(start.Options))
            {
                start.RegisterSyntaxTreeAction(file => ReportPragmas(file, descriptor));
                start.RegisterSyntaxNodeAction(attribute => ReportAttribute(attribute, descriptor), SyntaxKind.Attribute);
                start.RegisterCompilationEndAction(end => ReportSettings(end, descriptor));
            }
        }
    ),
    // No pragma, no .editorconfig and no NoWarn switches this one off.
    WellKnownDiagnosticTags.NotConfigurable
)
{
    // Snippers.targets names the package. Any name but Tolerant counts as Harsh, so a changed one switches nothing off.
    private static bool TakesHarsh(AnalyzerOptions options) =>
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GlobalOptions,
            "build_property.SnippersPackageName"
        ).Any(name => name != "Snippers.Tolerant");

    private static void ReportPragmas(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (
            var pragma in
                context.Tree.GetRoot(context.CancellationToken)
                    .DescendantNodes(descendIntoTrivia: true)
                    .OfType<PragmaWarningDirectiveTriviaSyntax>()
                    .Where(pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword))
        )
            foreach (
                var rule in
                    DisabledRules(pragma)
                        .Where(id =>
                            !new IsApprovedException(id, context.Tree.FilePath, context.Options, context.CancellationToken)
                                .Holds()
                        )
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, pragma.GetLocation(), $"A pragma switches off {rule} here.")
                );
    }

    /// <summary>The rules that the pragma names, or all of them where it names no code.</summary>
    private static IEnumerable<string> DisabledRules(PragmaWarningDirectiveTriviaSyntax pragma) =>
        pragma.ErrorCodes.Count == 0
            ? new[] { "every rule" }
            : pragma.ErrorCodes
                .Select(code => $"{code}")
                .Where(IsRuleId);

    private static void ReportAttribute(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (
            context.Node is AttributeSyntax { ArgumentList: { } list } attribute &&
            context.SemanticModel.GetSymbolInfo(attribute, context.CancellationToken).Symbol is IMethodSymbol
            {
                ContainingType.Name: "SuppressMessageAttribute"
            }
        )
            foreach (
                var id in
                    list.Arguments
                        .Select(argument => context.SemanticModel.GetConstantValue(argument.Expression, context.CancellationToken))
                        .Select(value => $"{value.Value}")
                        .Where(IsRuleId)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, attribute.GetLocation(), $"An attribute switches off {id}.")
                );
    }

    private static void ReportSettings(CompilationAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var setting in new LoweredSettings(context.Compilation, context.Options, context.CancellationToken))
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, Location.None, setting)
            );
    }

    // The category of an attribute is the word Snippers, which has no digit after its first six letters.
    private static bool IsRuleId(string text) =>
        text.StartsWith("SNIP", StringComparison.OrdinalIgnoreCase) &&
        text.Skip("SNIP".Length)
            .Take(1)
            .Any(char.IsDigit);
}
