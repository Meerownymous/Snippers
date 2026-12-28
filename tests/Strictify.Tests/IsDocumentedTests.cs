using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Strictify.Tests;

public sealed class IsDocumentedTests
{
    [Theory]
    [InlineData("/// <summary>A person.</summary>", true)]
    [InlineData("/// <inheritdoc/>", true)]
    [InlineData("/** <summary>A person.</summary> */", true)]
    [InlineData("/**\n * <summary>A person.</summary>\n */", true)]
    [InlineData("/**/", false)]
    [InlineData("// A person.", false)]
    [InlineData("//// A person.", false)]
    [InlineData("/* A person. */", false)]
    [InlineData("", false)]
    public void Holds_ReadsTheDocCommentOfAProjectWithoutDocumentationFile(string comment, bool read) =>
        Assert.Equal(
            read,
            new IsDocumented(
                new SnippetDeclarations(
                    CSharpSyntaxTree.ParseText(
                        $"{comment}\npublic interface IPerson {{ }}",
                        new CSharpParseOptions(documentationMode: DocumentationMode.None)
                    )
                ).Single()
            ).Holds()
        );

    [Theory]
    [InlineData("/// <summary>A person.</summary>", true)]
    [InlineData("/** <summary>A person.</summary> */", true)]
    [InlineData("// A person.", false)]
    public void Holds_ReadsTheDocCommentOfAProjectWithDocumentationFile(string comment, bool read) =>
        Assert.Equal(
            read,
            new IsDocumented(
                new SnippetDeclarations($"{comment}\npublic interface IPerson {{ }}")
                    .Single()
            ).Holds()
        );

    [Theory]
    [InlineData("void Greet();", "Greet")]
    [InlineData("event System.Action Greeted;", "Greeted")]
    [InlineData("string Name { get; }", "Name")]
    public void Holds_ReadsTheDocCommentOfAMember(string member, string name) =>
        Assert.True(
            new IsDocumented(
                new SnippetDeclarations($"public interface IPerson {{\n/// <summary>A greeting.</summary>\n{member} }}")
                    .Single()
                    .GetMembers(name)
                    .Single()
            ).Holds()
        );

    [Fact]
    public void Holds_LeavesAMemberWithoutTheCommentOfItsClass() =>
        Assert.False(
            new IsDocumented(
                new SnippetDeclarations("/// <summary>A person.</summary>\npublic interface IPerson { void Greet(); }")
                    .Single()
                    .GetMembers("Greet")
                    .Single()
            ).Holds()
        );
}
