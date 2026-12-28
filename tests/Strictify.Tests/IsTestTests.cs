using Xunit;

namespace Strictify.Tests;

public sealed class IsTestTests
{
    [Theory]
    [InlineData("[Xunit.Fact]", true)]
    [InlineData("[Xunit.Theory]", true)]
    [InlineData("[System.Obsolete]", false)]
    [InlineData("", false)]
    public void Holds_IsTrueOfAMethodThatXunitRuns(string attribute, bool run) =>
        Assert.Equal(
            run,
            new IsTest(
                new SnippetDeclarations($"public class PersonTests {{ {attribute} public void Greets() {{ }} }}")
                    .Single()
                    .GetMembers("Greets")
                    .Single()
            ).Holds()
        );
}
