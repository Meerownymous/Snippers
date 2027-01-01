using Microsoft.CodeAnalysis;
using Xunit;

namespace Snippers.Tests;

public sealed class AuthoredNameTests
{
    [Theory]
    [InlineData("string Name { get; }", "Name")]
    [InlineData("string Name();", "Name")]
    public void Value_NamesAGetterAfterItsProperty(string member, string name) =>
        Assert.Equal(
            name,
            new AuthoredName(
                new SnippetDeclarations($"public interface IPerson {{ {member} }}")
                    .Single()
                    .GetMembers()
                    .OfType<IMethodSymbol>()
                    .Single()
            ).Value()
        );
}
