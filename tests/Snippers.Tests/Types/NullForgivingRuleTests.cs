using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class NullForgivingRuleTests
{
    [Theory]
    [InlineData("string Text(string? post) => post!;")]
    [InlineData("int Length(string? post) => post!.Length;")]
    [InlineData("string Text() => default!;")]
    public void Rule_ReportsTheNullForgivingSign(string member) =>
        Assert.Equal(
            ["SNIP1024_NullForgiving"],
            new ReportedIds(new NullForgivingRule(), $"#nullable enable\nclass Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("bool Differs(string post, string other) => post != other;")]
    [InlineData("bool Inverted(bool read) => !read;")]
    [InlineData("string? Text(string? post) => post;")]
    public void Rule_PassesAnInequalityAndALogicalNot(string member) =>
        Assert.Empty(
            new ReportedIds(new NullForgivingRule(), $"#nullable enable\nclass Posts {{ {member} }}")
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new NullForgivingRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
