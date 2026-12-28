using Snippers.Approval;
using Xunit;

namespace Snippers.Tests.Approval;

public sealed class UnapprovedExceptionRuleTests
{
    [Theory]
    [InlineData("#pragma warning disable SNIP1016_NullLiteral\npublic class Post { }")]
    [InlineData("#pragma warning disable CS0168, SNIP1016_NullLiteral\npublic class Post { }")]
    [InlineData("#pragma warning disable\npublic class Post { }")]
    [InlineData("public class Post\n{\n#pragma warning disable SNIP1016_NullLiteral\n    public int Likes() => 1;\n}")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Snippers\", \"SNIP1016_NullLiteral\")]\npublic class Post { }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Snippers\", \"SNIP1016_NullLiteral:Null\")]\npublic class Post { }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(checkId: \"SNIP1016_NullLiteral\", category: \"Snippers\")]\npublic class Post { }")]
    [InlineData("using Quiet = System.Diagnostics.CodeAnalysis.SuppressMessageAttribute;\n[Quiet(\"Snippers\", \"SNIP1016_NullLiteral\")]\npublic class Post { }")]
    [InlineData("[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(\"Snippers\", \"SNIP1016_NullLiteral\")]")]
    public void Rule_ReportsAnUnapprovedException(string snippet) =>
        Assert.Equal(
            ["SNIP1027_UnapprovedException"],
            new HarshReportedIds(new UnapprovedExceptionRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachRuleOfAPragma() =>
        Assert.Equal(
            ["SNIP1027_UnapprovedException", "SNIP1027_UnapprovedException"],
            new HarshReportedIds(
                new UnapprovedExceptionRule(),
                "#pragma warning disable SNIP1016_NullLiteral, SNIP1022_ClassQuestion\npublic class Post { }"
            )
        );

    [Theory]
    [InlineData("generated_code = true")]
    [InlineData("dotnet_analyzer_diagnostic.severity = none")]
    [InlineData("dotnet_analyzer_diagnostic.category-Snippers.severity = warning")]
    public void Rule_ReportsAKeyThatLowersManyRules(string line) =>
        Assert.Equal(
            ["SNIP1027_UnapprovedException"],
            new HarshReportedIds(new UnapprovedExceptionRule(), "public class Post { }", line)
        );

    [Theory]
    [InlineData("generated_code = false")]
    [InlineData("dotnet_analyzer_diagnostic.severity = error")]
    [InlineData("snippers.empty_types = Terms")]
    public void Rule_PassesAKeyThatLowersNothing(string line) =>
        Assert.Empty(
            new HarshReportedIds(new UnapprovedExceptionRule(), "public class Post { }", line)
        );

    [Theory]
    [InlineData("#pragma warning disable CS0168\npublic class Post { }")]
    [InlineData("#pragma warning restore SNIP1016_NullLiteral\npublic class Post { }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Usage\", \"CA1801\")]\npublic class Post { }")]
    public void Rule_PassesWhatSwitchesOffNoRule(string snippet) =>
        Assert.Empty(
            new HarshReportedIds(new UnapprovedExceptionRule(), snippet)
        );

    [Fact]
    public void Rule_IsSilentWithTolerant() =>
        Assert.Empty(
            new ReportedIds(
                new UnapprovedExceptionRule(),
                "#pragma warning disable SNIP1016_NullLiteral\npublic class Post { }",
                "build_property.SnippersPackageName = Snippers.Tolerant"
            )
        );

    [Fact]
    public void Rule_ReportsWithAPackageOfAnotherName() =>
        Assert.Contains(
            "SNIP1027_UnapprovedException",
            new ReportedIds(
                new UnapprovedExceptionRule(),
                "#pragma warning disable SNIP1016_NullLiteral\npublic class Post { }",
                "build_property.SnippersPackageName = Renamed"
            )
        );
}
