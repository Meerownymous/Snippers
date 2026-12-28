using Xunit;

namespace Strictify.Tests;

public sealed class IsPubliclyVisibleTests
{
    [Theory]
    [InlineData("public class Person { public class Name { } }", true)]
    [InlineData("class Person { public class Name { } }", false)]
    [InlineData("public class Person { private class Name { } }", false)]
    public void Holds_AsksForEverythingAround(string snippet, bool visible) =>
        Assert.Equal(
            visible,
            new IsPubliclyVisible(
                new SnippetDeclarations(snippet)
                    .Single()
                    .GetTypeMembers("Name")
                    .Single()
            ).Holds()
        );
}
