using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class IsReferencedNamespaceTests
{
    [Theory]
    [InlineData("Shop.Entities", true)]
    [InlineData("Shop", true)]
    [InlineData("Shop.Entites", false)]
    [InlineData("Web.Entities", false)]
    public void Holds_IsTrueOfANamespaceInAReference(string name, bool holds) =>
        Assert.Equal(
            holds,
            new IsReferencedNamespace(
                name,
                CSharpCompilation.Create(
                    "Web",
                    [
                        CSharpSyntaxTree.ParseText("namespace Web.Entities { public sealed class Page { } }")
                    ],
                    [
                        new ShopReferenceScalar()
                            .Value()
                    ]
                )
            ).Holds()
        );
}
