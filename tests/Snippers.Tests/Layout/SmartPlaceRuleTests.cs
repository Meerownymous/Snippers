using Snippers.Layout;
using Xunit;

namespace Snippers.Tests.Layout;

public sealed class SmartPlaceRuleTests
{
    [Theory]
    [InlineData("public static partial class PostSmarts { public static IPosts Trimmed(this IPosts posts) => new TrimmedPosts(posts); }")]
    [InlineData("public static partial class PostSmarts { public static TrimmedPosts Trimmed(this IPosts posts) { return new TrimmedPosts(posts); } }")]
    [InlineData("public static partial class PostSmarts { public static IPosts Trimmed(this IPosts posts) => posts.With(new TrimmedPosts(posts)); }")]
    [InlineData("public static partial class PostSmarts { public static IPosts Trimmed(this IPosts posts) => new TrimmedPosts(posts); public static IPosts Trimmed(this IPosts posts, IPosts more) => new TrimmedPosts(more); }")]
    public void Rule_ReportsASmartInAnotherFileOnce(string smarts) =>
        Assert.Equal(
            "'Trimmed' makes a 'TrimmedPosts'. Move it into the file of that class, into a partial class 'PostSmarts'.",
            Assert.Single(
                new ReportedDiagnostics(
                    new SmartPlaceRule(),
                    new PostFiles($"namespace Shop; {smarts}")
                )
            ).GetMessage()
        );

    [Fact]
    public void Rule_ReportsAWholeClassBesideTheMadeOne() =>
        Assert.Equal(
            "'Trimmed' makes a 'TrimmedPosts'. Make 'PostSmarts' partial, so the file of each other class can add to it.",
            Assert.Single(
                new ReportedDiagnostics(
                    new SmartPlaceRule(),
                    new PostFiles("", "public static class PostSmarts { public static IPosts Trimmed(this IPosts posts) => new TrimmedPosts(posts); }")
                )
            ).GetMessage()
        );

    [Theory]
    [InlineData("namespace Shop; public static partial class PostSmarts { public static string FirstPost(this IPosts posts) => posts.Post(1); }")]
    [InlineData("namespace Shop; public static partial class PostSmarts { public static string FirstPost(this IPosts posts) => new TrimmedPosts(posts).Post(1); }")]
    [InlineData("namespace Shop; public static partial class PostSmarts { public static System.Exception Failed(this IPosts posts) => new System.Exception(posts.Post(1)); }")]
    [InlineData("namespace Shop; public static partial class PostSmarts { public static IPosts Trimmed(IPosts posts) => new TrimmedPosts(posts); }")]
    [InlineData("namespace Shop.Pages; public static class PostSmarts { public static IPosts Trimmed(this IPosts posts) => new TrimmedPosts(posts); }")]
    [InlineData("namespace Shop; public static partial class PostSmarts { public static IPosts Joined(this IPosts posts, IPosts more) => new JoinedPosts(posts, more); } public sealed class JoinedPosts(IPosts first, IPosts second) : IPosts { public string Post(int id) => first.Post(id); public IPosts With(IPosts more) => second; }")]
    [InlineData("namespace Shop; public static class PostSmarts { public static IPosts Kept(this IPosts posts) => new KeptPosts(posts); private sealed class KeptPosts(IPosts inner) : IPosts { public string Post(int id) => inner.Post(id); public IPosts With(IPosts more) => more; } }")]
    public void Rule_PassesASmartThatHasNoOtherPlace(string smarts) =>
        Assert.Empty(
            new ReportedIds(
                new SmartPlaceRule(),
                new PostFiles(smarts)
            )
        );

    [Fact]
    public void Rule_PassesFurtherOverloadsInOtherFiles() =>
        Assert.Empty(
            new ReportedIds(
                new SmartPlaceRule(),
                new PostFiles(
                    "namespace Shop; public static partial class PostSmarts { public static IPosts Trimmed(this IPosts posts, IPosts more) => new TrimmedPosts(more); }",
                    "public static partial class PostSmarts { public static IPosts Trimmed(this IPosts posts) => new TrimmedPosts(posts); }"
                )
            )
        );
}
