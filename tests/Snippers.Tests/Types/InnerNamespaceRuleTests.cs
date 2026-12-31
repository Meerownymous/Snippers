using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class InnerNamespaceRuleTests
{
    [Theory]
    [InlineData("public sealed class Page { public Shop.Entities.Order Order() => throw new System.Exception(); }")]
    [InlineData("using Shop.Entities; public sealed class Page { public System.Collections.Generic.List<Order> Orders() => throw new System.Exception(); }")]
    [InlineData("using Shop.Entities.Values; public sealed class Page { public string City(object value) => value is Address ? \"\" : \"\"; }")]
    [InlineData("public sealed class Page { public string Name() => nameof(Shop.Entities.Order); }")]
    [InlineData("using static Shop.Entities.Order; public sealed class Page { }")]
    [InlineData("using Orders = Shop.Entities.Box<int>; public sealed class Page { }")]
    [InlineData("public sealed class Page { public int Id() { var order = Shop.UseCases.Ordering.Newest(); return order.Id; } }")]
    [InlineData("public sealed class Page { public int Id() { var ids = 0; foreach (var order in Shop.UseCases.Ordering.All()) ids += order.Id; return ids; } }")]
    [InlineData("public sealed class Page { public object Saved() => Shop.UseCases.Ordering.Save(new(1)); }")]
    [InlineData("[Shop.Entities.Stored] public sealed class Page { }")]
    public void Rule_ReportsANameOfAnotherProject(string snippet) =>
        Assert.Equal(
            ["SNIP1033_InnerNamespace"],
            new ReportedIds(
                new InnerNamespaceRule(),
                [
                    CSharpSyntaxTree.ParseText(snippet, path: "Page.cs")
                ],
                "snippers.inner_namespaces = Shop.Entities",
                new ShopReferenceScalar()
                    .Value()
            )
        );

    [Theory]
    [InlineData("using Shop.Entities; public sealed class Page { }")]
    [InlineData("public sealed class Page { public Shop.Entities.Values.Mood Mood() => Shop.Entities.Values.Mood.Glad; }")]
    [InlineData("public sealed class Page { public Shop.EntitiesOfAll.Total Total() => new(1); }")]
    [InlineData("public sealed class Page { public object Text() { var text = Shop.UseCases.Ordering.Text(); return text; } }")]
    [InlineData("/// <summary>Shows an <see cref=\"Shop.Entities.Order\"/>.</summary>\npublic sealed class Page { }")]
    [InlineData("namespace Shop.Entities { public sealed record Draft(int Id); public sealed class Page { public Draft Draft() => new(1); } }")]
    public void Rule_PassesEverythingElse(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new InnerNamespaceRule(),
                [
                    CSharpSyntaxTree.ParseText(snippet, path: "Page.cs")
                ],
                "snippers.inner_namespaces = Shop.Entities",
                new ShopReferenceScalar()
                    .Value()
            )
        );

    [Theory]
    [InlineData("Page.cs", "", "")]
    [InlineData("Page.cs", "snippers.inner_namespaces = Shop.Entities\nbuild_property.IsTestProject = true", "")]
    [InlineData("Page.cs", "snippers.inner_namespaces = Shop.Entities\nbuild_property.IsTestProject = True", "")]
    [InlineData("Page.cs", "snippers.inner_namespaces = Shop.Entities\nbuild_property.IsTestProject = false", "SNIP1033_InnerNamespace")]
    [InlineData("Page.cs", "snippers.inner_namespaces = Shop.Other, Shop.Entities", "SNIP1033_InnerNamespace")]
    [InlineData("Page.g.cs", "snippers.inner_namespaces = Shop.Entities", "")]
    public void Rule_ReportsOnlyWhereTheOptionsAsk(string path, string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new InnerNamespaceRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed class Page { public string Name() => nameof(Shop.Entities.Order); }", path: path)
                    ],
                    editorConfig,
                    new ShopReferenceScalar()
                        .Value()
                )
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new InnerNamespaceRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
