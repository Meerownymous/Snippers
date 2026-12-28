using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class NullLiteralRuleTests
{
    [Theory]
    [InlineData("public class Post { public string Title() => null; }")]
    [InlineData("public class Post { public bool Untitled(string title) => title is null; }")]
    [InlineData("public class Post { public bool Untitled(string title) => title == null; }")]
    [InlineData("public class Post { public bool Titled(string title) => title is not null; }")]
    [InlineData("public class Post { public bool Titled(string title) => title != null; }")]
    [InlineData("public class Post { private readonly string title = null; public string Title() => title; }")]
    [InlineData("public class Post { public string Titled(string title = null) => title; }")]
    [InlineData("public class Post { public int? Likes() => null; }")]
    public void Rule_ReportsTheNullLiteral(string snippet) =>
        Assert.Equal(
            ["SNIP1016_NullLiteral"],
            new ReportedIds(new NullLiteralRule(), snippet)
        );

    [Theory]
    [InlineData("public class Post { public string Title(string title) => title ?? string.Empty; }")]
    [InlineData("public class Post { public int? Likes() => default; }")]
    [InlineData("public class Post { public string Title() => \"null\"; }")]
    [InlineData("/// <summary>Never <see langword=\"null\"/>.</summary>\npublic class Post { }")]
    [InlineData("#nullable enable\npublic class Post { public string? Title(string? title) => title; }")]
    public void Rule_PassesWhatIsNoNullLiteral(string snippet) =>
        Assert.Empty(
            new ReportedIds(new NullLiteralRule(), snippet)
        );

    [Theory]
    [InlineData("bool Set(string name) => System.Environment.GetEnvironmentVariable(name) is not null;")]
    [InlineData("bool Set(string name) => System.Environment.GetEnvironmentVariable(name) != null;")]
    [InlineData("bool Set(string name) => null != System.Environment.GetEnvironmentVariable(name);")]
    [InlineData("string Set(string name) => System.Environment.GetEnvironmentVariable(name) is null ? \"none\" : \"some\";")]
    [InlineData("string Set(string name) => System.Environment.GetEnvironmentVariable(name) is { } value ? value : \"none\";")]
    [InlineData("bool Nested(System.Type type) => type.DeclaringType is not null;")]
    [InlineData("string Set(string name) => System.Environment.GetEnvironmentVariable(name) switch { null => \"\", var value => value };")]
    [InlineData("string Set(string name) { switch (System.Environment.GetEnvironmentVariable(name)) { case null: return \"\"; default: return name; } }")]
    [InlineData("bool Bare(System.Exception failure) => failure is { InnerException: null };")]
    [InlineData("bool Bare(System.Exception failure) => failure is { InnerException: null or { InnerException: null } };")]
    [InlineData("bool Undated(System.Net.Http.Headers.HttpContentHeaders headers) => headers.LastModified == null;")]
    [InlineData("async System.Threading.Tasks.Task<bool> Ended(System.IO.TextReader reader) => await reader.ReadLineAsync() is null;")]
    [InlineData("void Clear(string name) => System.Environment.SetEnvironmentVariable(name, null);")]
    [InlineData("System.Exception Failure() => new System.Exception(\"gone\", null);")]
    [InlineData("[System.Obsolete(null)] void Clear() { }")]
    [InlineData("void Clear(System.Net.Http.HttpClient client) => client.BaseAddress = null;")]
    public void Rule_PassesTheNullThatMeetsAThirdPartyApiAtOnce(string member) =>
        Assert.Empty(
            new ReportedIds(new NullLiteralRule(), $"public class Post {{ {member} }}")
        );

    [Theory]
    [InlineData("bool Unknown(string[] titles) => System.Linq.Enumerable.FirstOrDefault(titles) is null;")]
    [InlineData("bool Unknown(System.Collections.Generic.Dictionary<string, string> titles) => titles[\"first\"] == null;")]
    [InlineData("async System.Threading.Tasks.Task<bool> Unknown(System.Threading.Tasks.Task<string> title) => await title is null;")]
    [InlineData("void Add(System.Collections.Generic.List<string> titles) => titles.Add(null);")]
    [InlineData("bool Unknown(string title) => ReferenceEquals(title, null);")]
    [InlineData("bool Unknown(string title) => Equals(title, null);")]
    [InlineData("bool Unknown(string name) { var value = System.Environment.GetEnvironmentVariable(name); return value is null; }")]
    [InlineData("string Set(string name) => System.Environment.GetEnvironmentVariable(name) is { } value ? value : null;")]
    [InlineData("bool Trimmed(string title) => title.Trim() is null;")]
    [InlineData("void Rename(string title) { } void Clear() => Rename(null);")]
    [InlineData("string Title { get; set; } void Clear() => Title = null;")]
    public void Rule_ReportsTheNullWhoseThirdPartyApiIsNotInSight(string member) =>
        Assert.Equal(
            ["SNIP1016_NullLiteral"],
            new ReportedIds(new NullLiteralRule(), $"public class Post {{ {member} }}")
        );

    [Fact]
    public void Rule_ReportsTheNullOfAnotherProjectOfTheCode() =>
        Assert.Equal(
            ["SNIP1016_NullLiteral"],
            new ReportedIds(
                new NullLiteralRule(),
                "public class Post { public bool Set(string name) => System.Environment.GetEnvironmentVariable(name) is null; }",
                "build_property.SnippersProjects = System.Private.CoreLib, System.Runtime.Extensions, System.Runtime"
            )
        );

    [Fact]
    public void Rule_PassesTheBorderOfAThirdPartyApiMarkedByAPragma() =>
        Assert.Empty(
            new ReportedIds(
                new NullLiteralRule(),
                """
                public class Post
                {
                    // System.Text.Json answers null for the JSON literal null.
                    #pragma warning disable SNIP1016_NullLiteral
                    public bool Untitled(string json) => System.Text.Json.JsonSerializer.Deserialize<string>(json) is null;
                    #pragma warning restore SNIP1016_NullLiteral
                }
                """
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new NullLiteralRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );

    [Fact]
    public void Rule_NamesThePragmaThatMarksTheBorder() =>
        Assert.Contains(
            "#pragma warning disable SNIP1016_NullLiteral",
            new NullLiteralRule()
                .SupportedDiagnostics[0]
                .MessageFormat
                .ToString()
        );
}
