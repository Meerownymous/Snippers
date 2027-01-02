using Microsoft.CodeAnalysis;
using Snippers.Layout;
using Xunit;

namespace Snippers.Tests.Layout;

public sealed class StepLineRuleTests
{
    [Fact]
    public void Rule_ReportsASecondCallOnTheLineOfTheFirst() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        likes.Distinct().Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACallBesideTheConstructionItFollows() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Place(int[] likes) =>
                        new System.Collections.Generic.List<int>(likes).IndexOf(1);
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsASecondCallBehindAConditionalAccess() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string? Author(string? author) =>
                        author?.Trim().ToUpper();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesOneCallAsTheOnlyArgument() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most(int likes, int shares) =>
                        Math.Abs(Math.Max(likes, shares));
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnArgumentBesideOneThatHoldsAStep() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most(int likes, int shares) =>
                        Math.Max(likes,
                            Math.Abs(shares)
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesATextOnTheLineOfItsCall() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;

                public class Likes
                {
                    public string Text(int likes) =>
                        string.Concat("likes: ",
                            Math.Abs(likes)
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesThePathOfARouteBesideItsVerb() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                public sealed record Value(string Name);
                public sealed class Search(string[] todos) { public Search Taking(Value value) => this; }
                public sealed class Get(string path, Search search);

                public class Routes
                {
                    public Get Todos(string[] todos) =>
                        new Get("/todos/{id}",
                            new Search(todos)
                                .Taking(new Value("id"))
                        );
                }
                """
            )
        );

    [Theory]
    [InlineData("LABEL")]
    [InlineData("label")]
    [InlineData("$\"{label}: \"")]
    [InlineData("Label(likes)")]
    public void Rule_PassesEachFormOfATextOnTheLineOfItsCall(string text) =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                $$"""
                using System;

                public class Likes
                {
                    private const string LABEL = "likes: ";

                    public string Text(string label, int likes) =>
                        string.Concat({{text}},
                            Math.Abs(likes)
                        );

                    private static string Label(int likes) => "likes: ";
                }
                """
            )
        );

    [Theory]
    [InlineData("likes")]
    [InlineData("\"\"\"likes: \"\"\"")]
    [InlineData("string.Concat(Math.Abs(likes))")]
    public void Rule_ReportsAnotherArgumentOnTheLineOfItsCall(string argument) =>
        Assert.NotEmpty(
            new ReportedIds(
                new StepLineRule(),
                $$"""
                using System;

                public class Likes
                {
                    public string Text(int likes) =>
                        string.Concat({{argument}},
                            Math.Abs(likes)
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAStepBesideATextOnTheLineOfItsCall() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;

                public class Likes
                {
                    public string Text(int likes) =>
                        string.Concat("likes: ", Math.Abs(likes));
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsATextBehindTheFirstArgument() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;

                public class Likes
                {
                    public string Text(int likes) =>
                        string.Concat(
                            likes, " likes",
                            Math.Abs(likes)
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACrowdedBodyBesideItsArrow() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public Func<int[], int> Most() =>
                        likes => Math.Abs(Math.Max(1, 2));
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACrowdedSourceBesideTheLoopItFeeds() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public void Show(int[] likes)
                    {
                        foreach (var like in likes.Distinct()
                            .Reverse()
                        )
                        {
                        }
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsTwoCallsBehindAClosingLine() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        ).Distinct().Count();
                    }
                }
                """
            )
        );

    [Theory]
    [InlineData("Show(Math.Abs(Math.Max(1, like)))")]
    [InlineData("Show(new(Math.Abs(like)))")]
    [InlineData("Show(Math.Abs(like).CompareTo(1))")]
    [InlineData("Show((Math.Abs(like) + 1).CompareTo(1))")]
    [InlineData("Show(Math.Abs(like) + Math.Abs(1))")]
    public void Rule_ReportsMoreThanOneStepInTheOnlyArgument(string call) =>
        Assert.NotEmpty(
            new ReportedDiagnostics(
                new StepLineRule(),
                $$"""
                using System;

                public class Likes
                {
                    public void All(int like)
                    {
                        {{call}};
                    }
                }
                """
            ).Where(diagnostic => diagnostic.Id.StartsWith("SNIP"))
        );

    [Theory]
    [InlineData("Show(Math.Abs(like))")]
    [InlineData("Show(Math.Abs(like) + 1)")]
    [InlineData("Show(new(new Like(1)))")]
    [InlineData("Show([Math.Abs(like)])")]
    [InlineData("Show(likes.Select(like => new Func<int>(() => Math.Abs(like))))")]
    [InlineData("Show(\n    likes.Select(like => new Func<int>(() => Math.Abs(like)))\n)")]
    public void Rule_PassesOneStepInTheOnlyArgument(string call) =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                $$"""
                using System;

                public class Likes
                {
                    public void All(int like)
                    {
                        {{call}};
                    }
                }
                """
            ).Where(id => id.StartsWith("SNIP"))
        );

    [Theory]
    [InlineData("public string Text(object known) => new object().ToString();")]
    [InlineData("public bool Same(object known) => known.Equals(new object().ToString());")]
    [InlineData("public async Task Pause() => await new Pauses().Next();")]
    public void Rule_PassesABareCallOnANewObjectWithoutArguments(string member) =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                $$"""
                using System.Threading.Tasks;

                public class Pauses
                {
                    public Task Next() => Task.CompletedTask;

                    {{member}}
                }
                """
            )
        );

    [Theory]
    [InlineData("new object().ToString().Trim();")]
    [InlineData("new object().ToString().Trim().Trim();")]
    [InlineData("new string('a', 1).Trim();")]
    [InlineData("new System.Text.StringBuilder().Append(1).ToString();")]
    public void Rule_ReportsAFurtherCallOnTheLineOfANewObject(string body) =>
        Assert.NotEmpty(
            new ReportedIds(
                new StepLineRule(),
                $$"""
                public class Labels
                {
                    public string Text() =>
                        {{body}}
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesOneCallBehindItsReceiver() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) => likes.Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesTheFirstCallBehindAProperty() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string? Length(string? text) => text?.Length.ToString();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallHoldingCallsWithoutArguments() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) => Math.Abs(likes.Count());
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesATargetTypedConstructionOfValuesAsAnArgument() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int First(System.Collections.Generic.List<int> likes) => likes[0];

                    public int Count(int[] likes) => First(new(likes));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConstructionOfValuesAsAnArgument() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(string Author, int Count, string Text);

                public class Likes(string author)
                {
                    private int Shown(Like like) => like.Count;

                    public int Show(string text) => Shown(new Like(author, 1, text.Trim()));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesConstructionsOfValuesSideBySide() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(string Author);

                public class Likes(string author)
                {
                    private string Shown(Like first, Like second) => first.Author + second.Author;

                    public string Show(Like like) => Shown(new Like(author), new Like(like.Author));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConstructionOfValuesInALaterCall() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(string Author);

                public class Likes(Like[] likes)
                {
                    public int Count(string author) =>
                        likes.Where(like => like.Author == author)
                            .Append(new Like(author))
                            .Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAConstructionThatHoldsACallWithArguments() =>
        Assert.Equal(
            ["SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(int Count);

                public class Likes
                {
                    private int Shown(Like like) => like.Count;

                    public int Show(int count) =>
                        Shown(new Like(Math.Abs(count)));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConstructionOfAConstructionOnTheLineOfItsCall() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(string Author);

                public sealed record Liked(Like Like);

                public class Likes(string author)
                {
                    private string Shown(Liked liked) => liked.Like.Author;

                    public string Show() =>
                        Shown(new Liked(new Like(author)));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConstructionOfAConstructionOnALineOfItsOwn() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public sealed record Like(string Author);

                public sealed record Liked(Like Like);

                public class Likes(string author)
                {
                    private string Shown(Liked liked) => liked.Like.Author;

                    public string Show() =>
                        Shown(
                            new Liked(new Like(author))
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesALambdaHoldingOneCall() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) => likes.Count(like => Math.Abs(like) > 1);
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAnonymousMethodHoldingOneCall() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) => likes.Count(delegate(int like) { return Math.Abs(like) > 1; });
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAnonymousMethodOnTheLineOfTheCallItIsAloneIn() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Threading.Tasks;

                public class Likes
                {
                    public Task Shown(int like) =>
                        Task.Run(delegate
                        {
                            Console.Write(
                                Math.Abs(like)
                            );
                        });
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsTheItemsOfACollectionThatHoldsAStep() =>
        Assert.Equal(
            ["SNIP2005_StepLine", "SNIP2005_StepLine"],
            new ReportedIds(
                new StepLineRule(),
                """
                using System;

                public class Likes
                {
                    public int[] Both(int like) => [like, Math.Abs(like)];
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAttribute() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                public class Likes
                {
                    [System.Obsolete(nameof(Likes) + "draft", false)]
                    public int[] None() => [];
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesOneStepForEachLine() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        Math.Abs(
                            likes.Where(like => like > 0)
                                .Count()
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesALambdaOnTheLineOfTheCallItIsAloneIn() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sum(int[] likes) =>
                        likes.Sum(like =>
                            Math.Abs(
                                Math.Max(like, 0)
                            )
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesCallsInsideAnInterpolation() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Count(int[] likes) => $"{likes.Distinct().Count()}";
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesCallsOnASpelledOutValue() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count() =>
                        "draft,paid".Split(',').Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesTheNameOfACallAsAValue() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Text() => string.Concat(nameof(Math.Abs).Trim());
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesALaterCallBehindAClosingLine() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        ).Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAwaitBehindTheArrowOfALambda() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public Func<Task<int>, Task<string>> Text() =>
                        async likes => await
                            likes.WaitAsync(TimeSpan.Zero)
                                .ContinueWith(count => "draft");
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAwaitBelowTheArrowOfALambda() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public Func<Task<int>, Task<string>> Text() =>
                        async likes =>
                            await likes.WaitAsync(TimeSpan.Zero)
                                .ContinueWith(count => "draft");
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new StepLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        Math.Abs(
                            likes.Distinct()
                                .Count()
                        );
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_AsksForALineBehindTheAwait() =>
        Assert.Equal(
            "A step shares this line with another one. Begin a new line with 'likes'.",
            new ReportedDiagnostics(
                new StepLineRule(),
                """
                using System.Threading.Tasks;
                public class Likes
                {
                    public async Task<int> Count(Task<int> likes) => await likes.WaitAsync(System.TimeSpan.Zero)
                        .WaitAsync(System.TimeSpan.Zero);
                }
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_NamesTheFirstLineOfARawString() =>
        Assert.Equal(
            "A step shares this line with another one. Begin a new line with '\"\"\"'.",
            new ReportedDiagnostics(
                new StepLineRule(),
                """"
                public class Text
                {
                    public string Of(int post) => string.Concat("""
                        draft
                        """,
                        System.Math.Abs(post)
                    );
                }
                """".Replace("\n", "\r\n")
            ).Select(diagnostic => diagnostic.GetMessage())
                .Single(message => message.Contains("\"\"\""))
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new StepLineRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
