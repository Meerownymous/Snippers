using Xunit;

namespace Strictify.Tests;

public sealed class IsTestClassTests
{
    [Theory]
    [InlineData("public class PersonTests { [Xunit.Fact] public void Greets() { } }", true)]
    [InlineData("public class PersonTests { public class Named { [Xunit.Fact] public void Greets() { } } }", true)]
    [InlineData("public class Person { public class Name { public int Length() => 3; } }", false)]
    public void Holds_IsTrueOfAClassThatHoldsOrNestsTests(string snippet, bool testing) =>
        Assert.Equal(
            testing,
            new IsTestClass(
                new SnippetDeclarations(snippet)
                    .Single()
            ).Holds()
        );
}
