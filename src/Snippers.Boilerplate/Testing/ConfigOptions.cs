using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate.Testing;

// The compiler asks for a base class here instead of an interface.
#pragma warning disable SNIP1003_InterfaceRequired
/// <summary>Options of one file, looked up by key.</summary>
public sealed class ConfigOptions(IReadOnlyDictionary<string, string> valueByKey) : AnalyzerConfigOptions
#pragma warning restore SNIP1003_InterfaceRequired
{
    public override IEnumerable<string> Keys => valueByKey.Keys;

    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
        valueByKey.TryGetValue(key, out value);
}
