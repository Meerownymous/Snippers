using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class InstantiatingSmartRuleTests
{
    [Theory]
    [InlineData("static IPosts Cached(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static IPosts Cached(this IPosts posts) { return new CachedPosts(posts); }")]
    [InlineData("static CachedPosts Cached(this IPosts posts) => new(posts);")]
    [InlineData("static IPosts AsCached(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static IPosts CachedPosts(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static IPosts Posts(this Func<int, string> post) => new AsPosts(post);")]
    [InlineData("static IPosts AsPosts(this Func<int, string> post) => new AsPosts(post);")]
    [InlineData("static IPosts AsPosts(this IPosts posts) => new AsPosts(posts.Post);")]
    [InlineData("static IPosts Cached(this IPosts posts) => new CachedPosts(new GivenPosts(Page.TITLE));")]
    [InlineData("static IPosts Given(this IPosts posts) => new GivenPosts(Page.Nobody);")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts(posts, others);")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts([posts, others]);")]
    [InlineData("static IPosts Joined(this IPosts posts, IPosts others) => new JoinedPosts(new[] { posts, others });")]
    [InlineData("static IPosts Joined(this (IPosts first, IPosts second) posts) => new JoinedPosts(posts.first, posts.second);")]
    [InlineData("static IPosts Joined(this (IPosts, IPosts) posts) => new JoinedPosts(posts.Item1, posts.Item2);")]
    [InlineData("static IPosts Joined(this (IPosts a, IPosts b, IPosts c, IPosts d, IPosts e, IPosts f, IPosts g, IPosts h) posts) => new JoinedPosts(posts.a, posts.h);")]
    public void Rule_PassesNewObjectOfNamesake(string method) =>
        Assert.Empty(new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method)));

    [Theory]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.With(new CachedPosts(others));")]
    [InlineData("static IPosts With(this IPosts posts, Func<int, string> post) => posts.With(new AsWith(post));")]
    [InlineData("static IPosts Given(this IPosts posts, string post) { return posts.With(new GivenPosts(post)); }")]
    public void Rule_PassesNewObjectHandedToTheExtendedOne(string method) =>
        Assert.Empty(new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method)));

    [Theory]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, string post) => new JoinedPosts(posts, new GivenPosts(post));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, string post) => new(posts, new GivenPosts(post));")]
    [InlineData("static IPosts And(this JoinedPosts posts, string post) => new JoinedPosts(posts, new GivenPosts(post));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, string post) { return new JoinedPosts(posts, new GivenPosts(post)); }")]
    [InlineData("static PostFeed And(this PostFeed feed, string post) => new PostFeed(feed, new GivenPosts(post));")]
    [InlineData("static PostFeed And(this PostFeed feed, string post, IPosts others) => new PostFeed(feed, others, new GivenPosts(post));")]
    public void Rule_PassesCopyOfTheExtendedOneWithNewPart(string method) =>
        Assert.Empty(new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method)));

    [Theory]
    [InlineData("static JoinedPosts Same(this JoinedPosts posts) => new JoinedPosts(posts);")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, IPosts others) => new JoinedPosts(posts, others);")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, string post) => new JoinedPosts(new GivenPosts(post));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, IPosts others) => new JoinedPosts(others, new CachedPosts(posts));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, JoinedPosts others) => new JoinedPosts(others, new CachedPosts(posts));")]
    [InlineData("static IPosts And(this IPosts posts, string post) => new JoinedPosts(posts, new GivenPosts(post));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, int id) => new JoinedPosts(posts, new GivenPosts(posts.Post(id)));")]
    [InlineData("static JoinedPosts And(this JoinedPosts posts, int id) => new JoinedPosts(posts, new AsPosts(other => posts.Post(id)));")]
    [InlineData("static PostFeed And(this PostFeed feed, IPosts others) => new PostFeed(feed, others);")]
    public void Rule_ReportsAnyOtherCopy(string method) =>
        Assert.Equal(
            ["SNIP1025_InstantiatingSmart"],
            new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method))
        );

    [Theory]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => others.With(new CachedPosts(posts));")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.With(others);")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.With(new JoinedPosts(others));")]
    [InlineData("static IPosts Cache(this IPosts posts, IPosts others) => posts.With(new CachedPosts(others));")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.With(new CachedPosts(others)).With(others);")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.With(others).With(new CachedPosts(others));")]
    [InlineData("static IPosts As(this IPosts posts, int id) => posts.With(new AsPosts(other => posts.Post(id)));")]
    [InlineData("static IPosts Given(this IPosts posts, int id) => posts.With(new GivenPosts(posts.Post(id)));")]
    [InlineData("static IPosts Joined(this Page page, IPosts others) => page.Posts.With(new JoinedPosts(others));")]
    [InlineData("static IPosts Cached(this Func<IPosts, IPosts> postsAsPosts, IPosts others) => postsAsPosts(new CachedPosts(others));")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => posts.Mixed(new CachedPosts(others));")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => PostMix.Mixed(posts, new CachedPosts(others));")]
    [InlineData("static void Cached(this IPosts posts, IPosts others) => posts.With(new CachedPosts(others));")]
    public void Rule_ReportsAnyOtherHandover(string method) =>
        Assert.Equal(
            ["SNIP1025_InstantiatingSmart"],
            new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method))
        );

    [Theory]
    [InlineData("static IPosts Trimmed(this IPosts posts) => new AsPosts(id => posts.Post(id).Trim());")]
    [InlineData("static IPosts Cached(this Page page) => new CachedPosts(page.Posts);")]
    [InlineData("static IPosts Given(this (Page page, int id) opened) => new GivenPosts(opened.page.Title);")]
    [InlineData("static IPosts Joined(this IPosts posts, (IPosts first, IPosts second) others) => new JoinedPosts(posts, others.first);")]
    [InlineData("static IPosts AsPosts(this IPosts posts) => new AsPosts(id => posts.Post(id).Trim());")]
    [InlineData("static IPosts Trimmed(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static IPosts Cache(this IPosts posts) => new CachedPosts(posts);")]
    [InlineData("static bool AreMany(this IPosts posts) => new AreMany(posts, 10, \"\").Holds();")]
    [InlineData("static string First(this IPosts posts) => posts.Post(1);")]
    [InlineData("static IPosts Twice(this IPosts posts) => posts.Cached();")]
    [InlineData("static IPosts Cached(this IPosts posts, IPosts others) => new CachedPosts(others.Cached());")]
    [InlineData("static IPosts Given(this IPosts posts) => new GivenPosts(posts.Post(1));")]
    [InlineData("static IPosts Given(this Page page) => new GivenPosts(page.Title);")]
    [InlineData("static IPosts Given(this string post) => new GivenPosts(post + \"!\");")]
    [InlineData("static IPosts Joined(this IPosts[] all) => new JoinedPosts([.. all]);")]
    [InlineData("static IPosts Same(this IPosts posts) => posts;")]
    [InlineData("static int Length(this string post) => post.Length;")]
    [InlineData("static string Text(this string post, bool known) => known ? post : \"none\";")]
    [InlineData("static async Task<string> Read(this Task<string> post) => await post;")]
    [InlineData("static IPosts Cached(this IPosts posts) { var cached = new CachedPosts(posts); return cached; }")]
    [InlineData("static void Remove(this IPosts posts) => posts.Post(1);")]
    [InlineData("static void Remove(this IPosts posts) { }")]
    [InlineData("static IEnumerable<IPosts> Cached(this IPosts posts) { yield return new CachedPosts(posts); }")]
    public void Rule_ReportsEverythingElse(string method) =>
        Assert.Equal(
            ["SNIP1025_InstantiatingSmart"],
            new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method))
        );

    [Theory]
    [InlineData("static Task<string> Read(this IPosts posts) => new ReadPost(posts);")]
    [InlineData("static Task<string> Read(this IPosts posts) { return new ReadPost(posts); }")]
    [InlineData("static IPosts Given(this IPosts posts) => new GivenPosts((string)new ReadPost(posts));")]
    public void Rule_ReportsAnObjectThatConvertsItself(string method) =>
        Assert.Equal(
            ["SNIP1025_InstantiatingSmart"],
            new ReportedIds(new InstantiatingSmartRule(), new PostSmartsFile(method))
        );

    [Fact]
    public void Rule_PassesAnObjectThatTheReturnedClassConverts() =>
        Assert.Empty(
            new ReportedIds(
                new InstantiatingSmartRule(),
                new PostSmartsFile("static PostOrNone Given(this string post) => new GivenPosts(post);")
            )
        );

    [Fact]
    public void Rule_NamesMethod() =>
        Assert.StartsWith(
            "'First' does more than make a new object",
            new ReportedDiagnostics(
                new InstantiatingSmartRule(),
                new PostSmartsFile("static string First(this IPosts posts) => posts.Post(1);")
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_PassesMethodThatExtendsNothing() =>
        Assert.Empty(
            new ReportedIds(
                new InstantiatingSmartRule(),
                new PostSmartsFile("static string Trimmed(string post) => post.Trim().ToUpper();")
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new InstantiatingSmartRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
