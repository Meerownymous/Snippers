using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Tests;

// The compiler asks for a base class in place of an interface.
#pragma warning disable SNIP1003_InterfaceRequired
/// <summary>The options of one file, each found by its key.</summary>
public sealed class ConfigOptions(IReadOnlyDictionary<string, string> valueByKey) : AnalyzerConfigOptions
#pragma warning restore SNIP1003_InterfaceRequired
{
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
        valueByKey.TryGetValue(key, out value);
}
