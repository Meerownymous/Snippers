using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Approval;
using Xunit;

namespace Snippers.Tests.Approval;

public sealed class UnusableOptionRuleTests
{
    [Theory]
    [InlineData("snippers.empty_type = Nothing", "No rule reads 'snippers.empty_type'.")]
    [InlineData("snippers.empty_types = Shop.Nothing", "'Shop.Nothing' in 'snippers.empty_types' is no simple name. Leave out the namespace and the brackets.")]
    [InlineData("snippers.empty_types = Nothing<>", "'Nothing<>' in 'snippers.empty_types' is no simple name. Leave out the namespace and the brackets.")]
    [InlineData("snippers.inner_namespaces = Shop.Entities.*", "'Shop.Entities.*' in 'snippers.inner_namespaces' is no namespace. Write its full name.")]
    [InlineData("snippers.inner_namespaces = Shop.entities", "'Shop.entities' in 'snippers.inner_namespaces' is spelled 'Shop.Entities' in the code.")]
    public void Rule_ReportsAnOptionThatNothingCanUse(string editorConfig, string mistake) =>
        Assert.Equal(
            [$"{mistake} As long as the option is wrong, a rule may miss code that breaks it."],
            new ReportedDiagnostics(
                new UnusableOptionRule(),
                "namespace Shop.Entities { public sealed class Blueprint<T> { } }",
                editorConfig
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("")]
    [InlineData("snippers.empty_types = Nothing\nsnippers.echoing_methods = Posts\nsnippers.interfaces_with_remarks = IOrders\nsnippers.interfaces_without_noun = IRule")]
    [InlineData("snippers.empty_types =")]
    [InlineData("snippers.inner_namespaces = Shop.Entities")]
    [InlineData("other.empty_type = Nothing")]
    public void Rule_PassesOptionsThatOtherProjectsNeed(string editorConfig) =>
        Assert.Empty(
            new ReportedIds(new UnusableOptionRule(), "public sealed class Page { }", editorConfig)
        );

    [Fact]
    public void Rule_ReportsAnOptionOfSeveralFilesOnce() =>
        Assert.Equal(
            ["SNIP1034_UnusableOption"],
            new ReportedIds(
                new UnusableOptionRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed class Cart { }", path: "Cart.g.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Page { }", path: "Page.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Shop { }", path: "Shop.cs")
                ],
                "snippers.empty_type = Nothing"
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new UnusableOptionRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
