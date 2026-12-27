using Strictify.Approval;
using Xunit;

namespace Strictify.Tests.Approval;

public sealed class UnapprovedExceptionRuleTests
{
    [Theory]
    [InlineData("#pragma warning disable STRICT1016\npublic class Post { }")]
    [InlineData("#pragma warning disable CS0168, STRICT1016\npublic class Post { }")]
    [InlineData("#pragma warning disable\npublic class Post { }")]
    [InlineData("public class Post\n{\n#pragma warning disable STRICT1016\n    public int Likes() => 1;\n}")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Strictify\", \"STRICT1016\")]\npublic class Post { }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Strictify\", \"STRICT1016:Null\")]\npublic class Post { }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(checkId: \"STRICT1016\", category: \"Strictify\")]\npublic class Post { }")]
    [InlineData("using Quiet = System.Diagnostics.CodeAnalysis.SuppressMessageAttribute;\n[Quiet(\"Strictify\", \"STRICT1016\")]\npublic class Post { }")]
    [InlineData("[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(\"Strictify\", \"STRICT1016\")]")]
    public void Rule_ReportsAnUnapprovedException(string snippet) =>
        Assert.Equal(
            ["STRICT1026"],
            new HarshReportedIds(new UnapprovedExceptionRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachRuleOfAPragma() =>
        Assert.Equal(
            ["STRICT1026", "STRICT1026"],
            new HarshReportedIds(
                new UnapprovedExceptionRule(),
                "#pragma warning disable STRICT1016, STRICT1022\npublic class Post { }"
            )
        );

    [Theory]
    [InlineData("generated_code = true")]
    [InlineData("dotnet_analyzer_diagnostic.severity = none")]
    [InlineData("dotnet_analyzer_diagnostic.category-Strictify.severity = warning")]
    public void Rule_ReportsAKeyThatLowersManyRules(string line) =>
        Assert.Equal(
            ["STRICT1026"],
            new HarshReportedIds(new UnapprovedExceptionRule(), "public class Post { }", line)
        );

    [Theory]
    [InlineData("generated_code = false")]
    [InlineData("dotnet_analyzer_diagnostic.severity = error")]
    [InlineData("strictify.empty_types = Terms")]
    public void Rule_PassesAKeyThatLowersNothing(string line) =>
        Assert.Empty(
            new HarshReportedIds(new UnapprovedExceptionRule(), "public class Post { }", line)
        );

    [Theory]
    [InlineData("#pragma warning disable CS0168\npublic class Post { }")]
    [InlineData("#pragma warning restore STRICT1016\npublic class Post { }")]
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
                "#pragma warning disable STRICT1016\npublic class Post { }",
                "build_property.StrictifyPackageName = Strictify.Tolerant"
            )
        );
}
