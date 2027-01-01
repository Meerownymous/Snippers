using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Boilerplate.Testing;

// The compiler asks for a base class here instead of an interface.
#pragma warning disable SNIP1003_InterfaceRequired
/// <summary>Options that an .editorconfig with these lines gives every C# file, read the same way as the compiler does.</summary>
public sealed class EditorConfigOptions(string lines) : AnalyzerConfigOptionsProvider
#pragma warning restore SNIP1003_InterfaceRequired
{
    public override AnalyzerConfigOptions GlobalOptions =>
        new ConfigOptions(Configs().GlobalConfigOptions.AnalyzerOptions);

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
        new ConfigOptions(
            Configs()
                .GetOptionsForSourcePath($"/{tree.FilePath}")
                .AnalyzerOptions
        );

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => GlobalOptions;

    private AnalyzerConfigSet Configs() =>
        AnalyzerConfigSet.Create(
            new[]
            {
                AnalyzerConfig.Parse($"[*.cs]\n{lines}", "/.editorconfig"),
                AnalyzerConfig.Parse($"is_global = true\n{BuildProperties()}", "/.globalconfig")
            }
        );

    private string BuildProperties() =>
        string.Join(
            '\n',
            lines.Split('\n')
                .Where(line => line.StartsWith("build_property."))
        );
}
