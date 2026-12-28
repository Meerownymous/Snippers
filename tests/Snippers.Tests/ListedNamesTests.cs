using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace Snippers.Tests;

public sealed class ListedNamesTests
{
    [Theory]
    [InlineData("snippers.empty_types = Nothing,Marker", "Nothing|Marker")]
    [InlineData("snippers.empty_types =  Nothing ,  Marker , ", "Nothing|Marker")]
    [InlineData("snippers.empty_types = Nothing # an order without lines", "Nothing")]
    [InlineData("snippers.empty_types =", "")]
    [InlineData("snippers.echoing_methods = Nothing", "")]
    [InlineData("snippers.empty_types = Nothing\n[Other.cs]\nsnippers.empty_types = Other", "Nothing")]
    public void Names_AreThoseThatTheEditorConfigListsForTheFile(string editorConfig, string names) =>
        Assert.Equal(
            names,
            string.Join(
                "|",
                new ListedNames(
                    new AnalyzerOptions(
                        [],
                        new EditorConfigOptions(editorConfig)
                    ),
                    Location.Create(
                        CSharpSyntaxTree.ParseText("public class Person { }", path: "Person.cs"),
                        new TextSpan(0, 6)
                    ),
                    "snippers.empty_types"
                )
            )
        );

    [Fact]
    public void Names_OfAPlaceOutsideTheCode_AreNone() =>
        Assert.Empty(
            new ListedNames(
                new AnalyzerOptions(
                    [],
                    new EditorConfigOptions("snippers.empty_types = Nothing")
                ),
                Location.None,
                "snippers.empty_types"
            )
        );
}
