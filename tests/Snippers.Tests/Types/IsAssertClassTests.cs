using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class IsAssertClassTests
{
    [Fact]
    public void Holds_NotWithoutXunit()
    {
        var compilation =
            CSharpCompilation.Create(
                "Snippet",
                [CSharpSyntaxTree.ParseText("public static class AssertOrder { }")]
            );
        Assert.False(
            new IsAssertClass(
                compilation.GetTypesByMetadataName("AssertOrder")
                    .Single(),
                compilation
            ).Holds()
        );
    }
}
