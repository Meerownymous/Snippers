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
                ).Concat(
                    InputNameWithoutBoundary(context)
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
        IsBoundaryUsed(context)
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
                    ("'snippers.boundary_interfaces' does nothing alone. Say what is stored with 'snippers.storing_types', or name the input with 'snippers.input_name'.", declared.Place)
                );

    private static IEnumerable<(string Mistake, Location Place)> InputNameWithoutBoundary(CompilationAnalysisContext context) =>
        IsListed(context, "snippers.input_name") && !IsListed(context, "snippers.boundary_interfaces")
            ? AuthoredFiles(context)
                .Take(1)
                .Select(file => ("'snippers.input_name' does nothing alone. Name the interface of a use case with 'snippers.boundary_interfaces'.", Location.Create(file, new TextSpan(0, 0))))
            : Enumerable.Empty<(string, Location)>();

    private static bool IsBoundaryUsed(CompilationAnalysisContext context) =>
        new[] { "snippers.input_name", "snippers.storing_types", "snippers.stored_types", "snippers.stored_namespaces", "snippers.inner_namespaces" }
            .Any(key => IsListed(context, key));

    private static bool IsListed(CompilationAnalysisContext context, string key) =>
        new ProjectNames(context.Compilation, context.Options, key)
            .Any();

    private static IEnumerable<SyntaxTree> AuthoredFiles(CompilationAnalysisContext context) =>
        context.Compilation
            .SyntaxTrees
            .Where(file =>
                !new IsGenerated(file, context.Options)
                    .Holds()
            );
}
