using Xunit;

namespace Strictify.Tests;

public sealed class HoldsTestsTests
{
    [Theory]
    [InlineData("public class PersonTests { public int Age() => 36; [Xunit.Fact] public void Greets() { } }", true)]
    [InlineData("public class Person { public int Age() => 36; }", false)]
    public void Holds_IsTrueOfAClassWithATest(string snippet, bool holding) =>
        Assert.Equal(
            holding,
            new HoldsTests(
                new SnippetDeclarations(snippet)
                    .Single()
            ).Holds()
        );
}
