using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class NullableSignatureRuleTests
{
    [Theory]
    [InlineData("string? Title() => \"\";")]
    [InlineData("int? Likes() => 1;")]
    [InlineData("void Rename(string? title) { }")]
    [InlineData("string? Title { get; set; }")]
    [InlineData("private string? title;")]
    [InlineData("System.Threading.Tasks.Task<string?> Title() => System.Threading.Tasks.Task.FromResult<string?>(\"\");")]
    [InlineData("System.Collections.Generic.List<string?> Titles() => new();")]
    [InlineData("(string? Title, int Likes) Whole() => (\"\", 1);")]
    [InlineData("string?[] Titles() => [];")]
    [InlineData("T? Same<T>(T value) => value;")]
    [InlineData("Post(string? title) { }")]
    [InlineData("delegate string? Titled();")]
    [InlineData("void Print() { string? Title() => \"\"; Title(); }")]
    [InlineData("record Draft(string Title) { public string? Shown() => Title; }")]
    [InlineData("class Titles : System.Collections.Generic.List<string?> { }")]
    [InlineData("event System.Action? Renamed;")]
    [InlineData("string? this[int index] => \"\";")]
    [InlineData("interface ITitled { string? Title(); }")]
    public void Rule_ReportsTheQuestionMarkInASignature(string member) =>
        Assert.Equal(
            ["SNIP1026_NullableSignature"],
            new ReportedIds(new NullableSignatureRule(), $"#nullable enable\npublic class Post {{ {member} }}")
        );

    [Theory]
    [InlineData("string Title(bool known) => known ? \"a\" : \"b\";")]
    [InlineData("string Folder() => System.Environment.GetEnvironmentVariable(\"F\") is { } folder ? folder : \"none\";")]
    [InlineData("string Folder() => System.Environment.GetEnvironmentVariable(\"F\") == null ? \"none\" : \"some\";")]
    [InlineData("int Length(string title) => title?.Length ?? 0;")]
    [InlineData("void Print() { string? title = \"\"; }")]
    [InlineData("object Titles() => new System.Collections.Generic.List<string?>();")]
    [InlineData("System.Type Likes() => typeof(int?);")]
    [InlineData("System.Func<string, int> Length() => (string? title) => 1;")]
    [InlineData("public override bool Equals(object? other) => true; public override int GetHashCode() => 1;")]
    [InlineData("class Order : System.Collections.Generic.IComparer<string> { int System.Collections.Generic.IComparer<string>.Compare(string? x, string? y) => 0; }")]
    [InlineData("class Failure : System.Exception { public override string? StackTrace => \"\"; } class LateFailure : Failure { public override string? StackTrace => \"\"; }")]
    public void Rule_PassesWhatIsNoSignatureOfTheCode(string member) =>
        Assert.Empty(
            new ReportedIds(new NullableSignatureRule(), $"#nullable enable\npublic class Post {{ {member} }}")
        );

    [Theory]
    [InlineData("record Draft(string? Title);")]
    [InlineData("record Draft(System.Collections.Generic.IReadOnlyList<string?> Titles);")]
    [InlineData("record struct Draft(int? Likes);")]
    [InlineData("record Draft { public string? Title { get; init; } }")]
    [InlineData("record Draft(string Title) { public Draft(string? title, int likes) : this($\"{title}{likes}\") { } }")]
    public void Rule_PassesTheValuesOfARecord(string declaration) =>
        Assert.Empty(
            new ReportedIds(new NullableSignatureRule(), $"#nullable enable\npublic {declaration}")
        );

    [Fact]
    public void Rule_NamesWhatMayBeNull() =>
        Assert.Contains(
            "'string?'",
            new ReportedDiagnostics(new NullableSignatureRule(), "#nullable enable\npublic class Post { string? Title() => \"\"; }")
                .Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new NullableSignatureRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
