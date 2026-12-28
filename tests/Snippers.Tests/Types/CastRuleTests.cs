using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class CastRuleTests
{
    [Theory]
    [InlineData("string Text(object post) => (string)post;")]
    [InlineData("string Text(object post) => ((string)(post));")]
    [InlineData("string Text(object post) => post as string;")]
    [InlineData("int? Likes(object post) => post as int?;")]
    [InlineData("string Text(string post) => post as string;")]
    [InlineData("object Boxed(int likes) => likes as object;")]
    [InlineData("int Likes(object post) => (int)post;")]
    [InlineData("T Of<T>(object post) => (T)post;")]
    [InlineData("object Wide(string post) => (object)post;")]
    [InlineData("System.Collections.IEnumerator Each(string post) => ((System.Collections.IEnumerable)post).GetEnumerator();")]
    public void Rule_ReportsACastOfAnObject(string member) =>
        Assert.Equal(
            ["SNIP1021_Cast"],
            new ReportedIds(new CastRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("int Likes(long likes) => (int)likes;")]
    [InlineData("int Likes(int? likes) => (int)likes;")]
    [InlineData("int Day(System.DayOfWeek day) => (int)day;")]
    [InlineData("object Boxed(int likes) => (object)likes;")]
    [InlineData("long Wide(int likes) => likes;")]
    [InlineData("object Wide(string post) => post;")]
    [InlineData("string Text(string post) => (string)post;")]
    [InlineData("string Text() => (string)null;")]
    [InlineData("string Text() => (string)default;")]
    [InlineData("string Text(System.Xml.Linq.XElement post) => (string)post;")]
    [InlineData("System.FormattableString Text(int likes) => (System.FormattableString)$\"{likes} likes\";")]
    [InlineData("object All() => (int[])[1, 2];")]
    [InlineData("void Each(object[] posts) { foreach (var post in posts) { } }")]
    public void Rule_PassesTheConversionOfAValue(string member) =>
        Assert.Empty(
            new ReportedIds(new CastRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("System.Func<int> Counted() => (System.Func<int>)(() => 42);")]
    [InlineData("System.Func<object> Texted() => (System.Func<object>)(() => \"text\");")]
    [InlineData("object Text() => \"text\"; System.Func<object> Texted() => (System.Func<object>)Text;")]
    [InlineData("object Counted() => (System.Linq.Expressions.Expression<System.Func<int>>)(() => 42);")]
    public void Rule_PassesACastThatTurnsALambdaIntoADelegate(string member) =>
        Assert.Empty(
            new ReportedIds(new CastRule(), $"class Posts {{ {member} }}")
        );

    [Fact]
    public void Rule_NamesTheTargetOfTheCast() =>
        Assert.StartsWith(
            "Drop the cast to 'string'",
            new ReportedDiagnostics(
                new CastRule(),
                "class Posts { string Text(object post) => (string)post; }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new CastRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
