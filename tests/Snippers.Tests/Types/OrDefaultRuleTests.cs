using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class OrDefaultRuleTests
{
    [Theory]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault();")]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(title => title.Length > 3);")]
    [InlineData("string First(string[] titles) => Enumerable.FirstOrDefault(titles);")]
    [InlineData("string Last(string[] titles) => titles.LastOrDefault();")]
    [InlineData("string Single(string[] titles) => titles.SingleOrDefault();")]
    [InlineData("string Third(string[] titles) => titles.ElementAtOrDefault(2);")]
    [InlineData("string First(IQueryable<string> titles) => titles.FirstOrDefault();")]
    [InlineData("int First(int[] likes) => likes.FirstOrDefault();")]
    [InlineData("string Title(Dictionary<int, string> titles) => titles.GetValueOrDefault(7);")]
    [InlineData("async Task<string> First(IAsyncEnumerable<string> titles) => await titles.FirstOrDefaultAsync();")]
    [InlineData("int? Length(string[] titles) => titles?.FirstOrDefault().Length;")]
    [InlineData("IQueryable<int> Lengths(IQueryable<string[]> titles) => titles.Select(all => all.FirstOrDefault().Length);")]
    [InlineData("bool Untitled(string[] titles) => titles.FirstOrDefault() is { };")]
    [InlineData("IEnumerable<string> Firsts(string[][] titles) => titles.Select(Enumerable.FirstOrDefault);")]
    public void Rule_ReportsASearchThatNamesNoMissingCase(string member) =>
        Assert.Equal(
            ["SNIP1035_OrDefault"],
            new ReportedIds(
                new OrDefaultRule(),
                $"using System.Collections.Generic; using System.Linq; using System.Threading.Tasks; public class Post {{ {member} }}"
            )
        );

    [Theory]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(default(string));")]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(defaultValue: default);")]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(title => title.Length > 3, default);")]
    [InlineData("object First(object[] titles) => titles.FirstOrDefault(defaultValue: default(string));")]
    public void Rule_ReportsADefaultThatNamesNothing(string member) =>
        Assert.Equal(
            ["SNIP1035_OrDefault"],
            new ReportedIds(new OrDefaultRule(), $"using System.Linq; public class Post {{ {member} }}")
        );

    [Theory]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(\"Untitled\");")]
    [InlineData("string First(string[] titles) => titles.FirstOrDefault(title => title.Length > 3, \"Untitled\");")]
    [InlineData("string Title(Dictionary<int, string> titles) => titles.GetValueOrDefault(7, \"Untitled\");")]
    [InlineData("string First(string[] titles) => titles.First();")]
    [InlineData("void Print(string[] titles) { foreach (var title in titles.Take(1)) System.Console.WriteLine(title); }")]
    [InlineData("int Likes(int? likes) => likes.GetValueOrDefault();")]
    [InlineData("string TitleOrDefault() => \"Untitled\"; string Title() => TitleOrDefault();")]
    public void Rule_PassesWhatNamesTheMissingCaseOrNeedsNone(string member) =>
        Assert.Empty(
            new ReportedIds(new OrDefaultRule(), $"using System.Collections.Generic; using System.Linq; public class Post {{ {member} }}")
        );

    [Fact]
    public void Rule_PassesAMethodOfAnotherProjectOfTheCode() =>
        Assert.Empty(
            new ReportedIds(
                new OrDefaultRule(),
                "using System.Linq; public class Post { string First(string[] titles) => titles.FirstOrDefault(); }",
                "build_property.SnippersProjects = System.Linq"
            )
        );

    [Fact]
    public void Rule_PassesAOneOfWithTheMissingCaseAsDefault() =>
        Assert.Empty(
            new UnionReadIds(
                new OrDefaultRule(),
                """
                using System.Linq;
                public class NoTitle { }
                public class Post
                {
                    public OneOf.OneOf<NoTitle, string> First(OneOf.OneOf<NoTitle, string>[] titles) =>
                        titles.FirstOrDefault(new NoTitle());
                }
                """
            )
        );

    [Fact]
    public void Rule_NamesTheCall() =>
        Assert.StartsWith(
            "'LastOrDefault'",
            new ReportedDiagnostics(
                new OrDefaultRule(),
                "using System.Linq; public class Post { string Last(string[] titles) => titles.LastOrDefault(); }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new OrDefaultRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
