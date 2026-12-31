using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Approval;

/// <summary>Everything in one option that no rule can use, with one sentence for each mistake.</summary>
public sealed class OptionMistakes(string key, AnalyzerConfigOptions options, Compilation compilation) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        (
            IsKnown()
                ? new ListedNames(options, key)
                    .SelectMany(Mistakes)
                    .Concat(
                        Surplus()
                    )
                : new[] { $"No rule reads '{key}'." }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<string> Surplus() =>
        new ListedNames(options, key)
            .Skip(1)
            .Where(_ => key == "snippers.input_name")
            .Take(1)
            .Select(_ => $"'{key}' has more than one name. Keep one.");

    private IEnumerable<string> Mistakes(string name) =>
        key switch
        {
            "snippers.stored_types" => OfFullName(name),
            "snippers.stored_namespaces" or "snippers.inner_namespaces" => OfNamespace(name),
            _ => OfName(name)
        };

    private bool IsKnown() =>
        typeof(RuleEnvelope).Assembly
            .GetManifestResourceNames()
            .Select(PageText)
            .Any(text => text.Contains($"\n{key} = "));

    private static string PageText(string page)
    {
        using var reader = new StreamReader(
            typeof(RuleEnvelope).Assembly.GetManifestResourceStream(page)
        );
        return reader.ReadToEnd();
    }

    private IEnumerable<string> OfFullName(string name) =>
        name.Split('.')
            .All(SyntaxFacts.IsValidIdentifier)
                ? Misspelled(
                    name,
                    SimilarNames(name)
                )
                : new[] { $"'{name}' in '{key}' is no name. Leave out the brackets." };

    private IEnumerable<string> OfName(string name) =>
        SyntaxFacts.IsValidIdentifier(name)
            ? Misspelled(
                name,
                SimilarNames(name)
            )
            : new[] { $"'{name}' in '{key}' is no simple name. Leave out the namespace and the brackets." };

    private IEnumerable<string> OfNamespace(string name) =>
        name.Split('.')
            .All(SyntaxFacts.IsValidIdentifier)
                ? Misspelled(
                    name,
                    SimilarNamespaces(name)
                )
                : new[] { $"'{name}' in '{key}' is no namespace. Write its full name." };

    private IEnumerable<string> Misspelled(string name, IReadOnlyCollection<string> similar) =>
        similar.Contains(name)
            ? Enumerable.Empty<string>()
            : similar.Take(1)
                .Select(actual => $"'{name}' in '{key}' is spelled '{actual}' in the code.");

    private string[] SimilarNames(string name) =>
        key is "snippers.boundary_interfaces" or "snippers.storing_types" or "snippers.stored_types"
            ? compilation.SourceModule
                .ReferencedAssemblySymbols
                .Append(compilation.Assembly)
                .SelectMany(assembly => assembly.TypeNames)
                .Select(known => known.Split('`')[0])
                .Where(known => known.Equals(name, StringComparison.OrdinalIgnoreCase))
                .ToArray()
            : Array.Empty<string>();

    private string[] SimilarNamespaces(string name) =>
        name.Split('.')
            .Aggregate(
                new[] { compilation.GlobalNamespace },
                (spaces, part) =>
                    spaces.SelectMany(space => space.GetNamespaceMembers())
                        .Where(space => space.Name.Equals(part, StringComparison.OrdinalIgnoreCase))
                        .ToArray()
            ).Select(space => space.ToDisplayString())
            .ToArray();
}
