using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Snippers.Approval;

/// <summary>Rule that reports an option that no rule can use, such as one with a misspelled key.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnusableOptionRule() : RuleEnvelope(
    "SNIP1034_UnusableOption",
    "An option does something",
    "{0} As long as the option is wrong, a rule may miss code that breaks it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationAction(compilation => Report(compilation, descriptor))
)
{
    private static void Report(CompilationAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var (mistake, place) in
            MistakesOfOptions(context)
                .Concat(
                    BoundariesWithoutStorage(context)
                )
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, place, mistake)
            );
    }

    private static IEnumerable<(string Mistake, Location Place)> MistakesOfOptions(CompilationAnalysisContext context) =>
        AuthoredFiles(context)
            .Select(file => (File: file, Options: context.Options.AnalyzerConfigOptionsProvider.GetOptions(file)))
            .SelectMany(source =>
                source.Options
                    .Keys
                    .Where(key => key.StartsWith("snippers.", StringComparison.Ordinal))
                    .Select(key =>
                        (
                            Key: key,
                            Names: string.Join(",", new ListedNames(source.Options, key)),
                            source.Options,
                            source.File
                        )
                    )
            ).GroupBy(option => (option.Key, option.Names))
            .Select(alike => alike.First())
            .SelectMany(option =>
                new OptionMistakes(option.Key, option.Options, context.Compilation)
                    .Select(mistake => (mistake, Location.Create(option.File, new TextSpan(0, 0))))
            );

    private static IEnumerable<(string Mistake, Location Place)> BoundariesWithoutStorage(CompilationAnalysisContext context) =>
        IsListed(context, "snippers.storing_types") || IsListed(context, "snippers.inner_namespaces") || IsListed(context, "snippers.stored_namespaces")
            ? Enumerable.Empty<(string, Location)>()
            : new DeclaredSymbols(context.Compilation.Assembly.GlobalNamespace)
                .Select(symbol =>
                    (
                        Symbol: symbol,
                        Place: new AuthoredLocation(symbol, context.Options)
                            .Value()
                    )
                ).Where(declared =>
                    declared.Symbol
                        .AllInterfaces
                        .Where(contract => contract.TypeArguments.Any(argument => argument.TypeKind != TypeKind.TypeParameter))
                        .Any(contract =>
                            new ListedNames(context.Options, declared.Place, "snippers.boundary_interfaces")
                                .Contains(contract.Name)
                        )
                ).Take(1)
                .Select(declared =>
                    ("'snippers.boundary_interfaces' needs 'snippers.storing_types', 'snippers.inner_namespaces' or 'snippers.stored_namespaces' beside it.", declared.Place)
                );

    private static bool IsListed(CompilationAnalysisContext context, string key) =>
        context.Compilation
            .SyntaxTrees
            .Any(file =>
                new ListedNames(
                    context.Options.AnalyzerConfigOptionsProvider.GetOptions(file),
                    key
                ).Any()
            );

    private static IEnumerable<SyntaxTree> AuthoredFiles(CompilationAnalysisContext context) =>
        context.Compilation
            .SyntaxTrees
            .Where(file =>
                !new IsGenerated(file, context.Options)
                    .Holds()
            );
}
