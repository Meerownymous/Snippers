using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class SmartWorkRuleTests
{
    [Theory]
    [InlineData("static IPosts Cached(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static IPosts Cached(this IPosts posts) { return new CachedPosts(posts); }")]
    [InlineData("static IPosts Cached(this IPosts posts) => new CachedPosts(new CachedPosts(posts));")]
    [InlineData("static IPosts Same(this IPosts posts) => posts;")]
    [InlineData("static bool AreMany(this IPosts posts) => new AreMany(posts, 10, nameof(posts)).Holds();")]
    [InlineData("static string First(this IPosts posts) => posts.Post(1);")]
    [InlineData("static void Remove(this IPosts posts) => posts.Post(1);")]
    [InlineData("static IPosts Twice(this IPosts posts) => posts.Cached();")]
    [InlineData("static IPosts Twice(this IPosts posts) => new CachedPosts(posts.Cached());")]
    [InlineData("static IPosts Both(this IPosts posts, IPosts others) => posts.With(others.Cached());")]
    [InlineData("static bool AreMany(this IPosts posts) => new AreMany(posts.Cached(), 10, \"\").Holds();")]
    [InlineData("static IPosts Made(this Func<int, string> post) => new AsPosts(post);")]
    [InlineData("static IPosts Made(this IPosts posts) => new AsPosts(posts.Post);")]
    [InlineData("static IPosts Made(this IPosts posts) => new AsPosts(id => { var post = posts.Post(id); return post.Trim(); });")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts(posts, others);")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts([posts, others]);")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts(new[] { posts, others });")]
    [InlineData("static Page Paged(this IPosts posts) => new Page { Posts = posts, Title = Page.TITLE, Author = Page.Nobody };")]
    [InlineData("static (IPosts, int) Counted(this IPosts posts, int count) => (posts, count);")]
    public void Rule_PassesMethodThatWraps(string method) =>
        Assert.Empty(
            new ReportedIds(new SmartWorkRule(), new PostSmartsFile(method))
        );

    [Theory]
    [InlineData("static int Length(this string post) => post.Length;", "post.Length")]
    [InlineData("static bool IsEmpty(this string post) => post == \"\";", "post == \"\"")]
    [InlineData("static string Short(this string post) => $\"{post}…\";", "$\"{post}…\"")]
    [InlineData("static string Text(this string post, bool known) => known ? post : \"none\";", "known ? post : \"none\"")]
    [InlineData("static string Shout(this IPosts posts) => posts.Post(1).ToUpper();", "posts.Post(1)")]
    [InlineData("static bool Any(this IPosts[] all) => all.OfType<CachedPosts>().Any();", "all.OfType<CachedPosts>()")]
    [InlineData("static IPosts Twice(this IPosts posts) => posts.Cached().Cached();", "posts.Cached()")]
    [InlineData("static IPosts Both(this IPosts posts, IPosts others) => posts.With(others.With(posts));", "others.With(posts)")]
    [InlineData("static IPosts Made(this IPosts posts) => new GivenPosts(posts.Post(1));", "posts.Post(1)")]
    [InlineData("static IPosts Made(this string post) => new GivenPosts(post + \"!\");", "post + \"!\"")]
    [InlineData("static IPosts Made(this string post) => new GivenPosts(string.Concat(post, post));", "string.Concat(post, post)")]
    [InlineData("static string Made(this string post) => Helped(post); static string Helped(string post) => post.Trim();", "Helped(post)")]
    [InlineData("static async Task<string> Read(this Task<string> post) => await post;", "await post")]
    [InlineData("static IPosts Joined(this IPosts[] all) => new JoinedPosts([.. all]);", ".. all")]
    public void Rule_ReportsWorkInItsPlace(string method, string work) =>
        Assert.Equal(
            work,
            new ReportedDiagnostics(new SmartWorkRule(), new PostSmartsFile(method))
                .Select(report =>
                    $"{report.Location.SourceTree}".Substring(
                        report.Location.SourceSpan.Start,
                        report.Location.SourceSpan.Length
                    )
                ).Single()
        );

    [Theory]
    [InlineData("static IPosts Cached(this IPosts posts) { var cached = new CachedPosts(posts); return cached; }")]
    [InlineData("static void Remove(this IPosts posts) { posts.Post(1); posts.Post(2); }")]
    [InlineData("static void Remove(this IPosts posts) { if (posts is CachedPosts) posts.Post(1); }")]
    [InlineData("static void Remove(this IPosts posts) { }")]
    public void Rule_ReportsSeveralStatementsByName(string method) =>
        Assert.Contains(
            "' does more than wrap what it extends.",
            new ReportedDiagnostics(new SmartWorkRule(), new PostSmartsFile(method))
                .Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("static string Trimmed(string post) => post.Trim().ToUpper();")]
    [InlineData("static string Trimmed(string post) { var trimmed = post.Trim(); return trimmed; }")]
    public void Rule_PassesMethodThatExtendsNothing(string method) =>
        Assert.Empty(
            new ReportedIds(new SmartWorkRule(), new PostSmartsFile(method))
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new SmartWorkRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
