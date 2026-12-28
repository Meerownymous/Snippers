using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Strictify.Tests;

public sealed class IsOfTheCodeTests
{
    [Theory]
    [InlineData("build_property.StrictifyProjects = Library", "App|Library")]
    [InlineData("build_property.StrictifyProjects = Library,Package", "App|Library|Package")]
    [InlineData("", "App")]
    public void Holds_IsTrueOfTheProjectAndOfThoseTheBuildNames(string editorConfig, string assemblies)
    {
        var compilation = CSharpCompilation.Create(
            "App",
            [],
            new PlatformReferences()
                .Append(
                    CSharpCompilation.Create("Library")
                        .ToMetadataReference()
                ).Append(
                    CSharpCompilation.Create("Package")
                        .ToMetadataReference()
                )
        );
        Assert.Equal(
            assemblies,
            string.Join(
                "|",
                compilation.SourceModule
                    .ReferencedAssemblySymbols
                    .Append(compilation.Assembly)
                    .Where(assembly =>
                        new IsOfTheCode(
                            assembly,
                            compilation,
                            new AnalyzerOptions(
                                [],
                                new EditorConfigOptions(editorConfig)
                            )
                        ).Holds()
                    ).Select(assembly => assembly.Name)
                    .Order()
            )
        );
    }
}
