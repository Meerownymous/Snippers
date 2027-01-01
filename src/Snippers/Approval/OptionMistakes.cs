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
                : new[] { $"No rule reads '{key}'." }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<string> Mistakes(string name) =>
        key == "snippers.inner_namespaces" ? OfNamespace(name) : OfName(name);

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

    private IEnumerable<string> OfName(string name) =>
        SyntaxFacts.IsValidIdentifier(name)
            ? Enumerable.Empty<string>()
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
