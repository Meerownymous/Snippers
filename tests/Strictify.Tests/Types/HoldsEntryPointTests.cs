using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class HoldsEntryPointTests
{
    [Theory]
    [InlineData("public class Program { private static void Main() { } }", true)]
    [InlineData("System.Console.WriteLine();", true)]
    [InlineData("public class Invoice { public void Main() { } }", false)]
    [InlineData("public class Invoice { private static void Pay() { } }", false)]
    public void Holds_IsTrueWhereTheProgramStarts(string snippet, bool starting) =>
        Assert.Equal(
            starting,
            new HoldsEntryPoint(
                new SnippetDeclarations(snippet)
                    .Single()
            ).Holds()
        );
}
