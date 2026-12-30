using System;

namespace Snippers.Types;

/// <summary>Whether a class has the name of a method, or that name followed by a noun.</summary>
// We ignore an As at the start of either name.
public sealed class IsNamesake(string className, string methodName) : FactEnvelope(
    () =>
        BeginsWithWords(
            WithoutAs(className),
            WithoutAs(methodName)
        )
)
{
    private const string AS = "As";

    private static string WithoutAs(string name) =>
        name.Length > AS.Length && BeginsWithWords(name, AS) ? name.Substring(AS.Length) : name;

    private static bool BeginsWithWords(string name, string words) =>
        name.StartsWith(words, StringComparison.Ordinal) &&
        (name.Length == words.Length || !char.IsLower(name[words.Length]));
}
