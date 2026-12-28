using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class IsAttributeTests
{
    [Theory]
    [InlineData("public class InvoicedAttribute : System.ComponentModel.DisplayNameAttribute { }", true)]
    [InlineData("public class InvoicedAttribute { }", false)]
    public void Holds_AsksForTheBaseClass(string snippet, bool deriving) =>
        Assert.Equal(
            deriving,
            new IsAttribute(
                new SnippetDeclarations(snippet)
                    .Single()
            ).Holds()
        );
}
