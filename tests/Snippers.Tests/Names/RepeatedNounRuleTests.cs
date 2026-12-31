using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class RepeatedNounRuleTests
{
    [Theory]
    [InlineData("IArchive<int> MappedArchive<T>(this IArchive<T> archive, System.Func<T, int> detailsAsMapped)", "Mapped")]
    [InlineData("IPriceList CachedPriceList(this IPriceList list)", "Cached")]
    [InlineData("IPosts CachedPosts(this PagedPosts posts, int pages)", "Cached")]
    [InlineData("IPosts FilteredPosts(this IPosts posts, Shop.Posts.Filter filter)", "Filtered")]
    [InlineData("IPosts FilteredPosts(this IPosts posts, PostsFilter filter)", "Filtered")]
    [InlineData("IPosts FilteredPosts(this IPosts posts, System.Func<IPosts, bool> isShown)", "Filtered")]
    [InlineData("PagedPosts FirstPosts(this IPosts posts, int count)", "First")]
    public void Rule_ReportsAnExtensionMethodThatEndsInTheNounOfItsObject(string signature, string shorter) =>
        Assert.StartsWith(
            $"'{signature.Split('(', '<', ' ').First(word => word.EndsWith(shorter) || word.StartsWith(shorter))}' repeats a noun that the object already has. Call it '{shorter}'",
            new ReportedDiagnostics(
                new RepeatedNounRule(),
                new ArchiveFiles(
                    $$"""
                    public static class Smarts { public static {{signature}} => throw new System.Exception(); }
                    """
                )
            ).Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("IArchive<int> Mapped<T>(this IArchive<T> archive, System.Func<T, int> detailsAsMapped)")]
    [InlineData("IInvoiceLink InvoiceLink(this IInvoice invoice)")]
    [InlineData("int PostsCount(this IPosts posts)")]
    [InlineData("int[] CountedPosts(this IPosts posts)")]
    [InlineData("string FirstPosts(this IPosts posts)")]
    [InlineData("IPosts Posts(this IPosts posts)")]
    [InlineData("IPriceList PriceList(this IPriceList list)")]
    [InlineData("IPosts FirstPost(this IPosts posts)")]
    [InlineData("IPosts Reposts(this IPosts posts)")]
    [InlineData("PagedPosts ShowingDraftPosts(this PagedPosts posts)")]
    [InlineData("string TrimmedString(this string text)")]
    [InlineData("IPosts AsPosts(this PagedPosts posts)")]
    [InlineData("IPosts WithoutPosts(this IPosts posts, int id)")]
    [InlineData("IPosts JoinedPosts(this IPosts posts, IPosts others)")]
    [InlineData("IPosts AllPosts(this IPosts posts)")]
    [InlineData("IPosts NewestPosts(this PagedPosts posts)")]
    [InlineData("IPosts ExceptPosts(this IPosts posts, int id)")]
    [InlineData("IPosts BetweenPosts(this IPosts posts, int id)")]
    [InlineData("IPosts BeforePosts(this IPosts posts, int id)")]
    [InlineData("IPosts AfterPosts(this IPosts posts, int id)")]
    [InlineData("IPosts IntoPosts(this IPosts posts, int id)")]
    [InlineData("IPosts UntilPosts(this IPosts posts, int id)")]
    [InlineData("IPosts UnderPosts(this IPosts posts, int id)")]
    [InlineData("IPosts OverPosts(this IPosts posts, int id)")]
    [InlineData("IPosts ViaPosts(this IPosts posts, int id)")]
    [InlineData("IPosts ButPosts(this IPosts posts, int id)")]
    [InlineData("System.Threading.Tasks.Task<IPosts> CachedPosts(this IPosts posts)")]
    [InlineData("IPosts[] CachedPosts(this IPosts posts)")]
    [InlineData("TPosts CachedPosts<TPosts>(this TPosts posts)")]
    [InlineData("IPosts JoinedPosts(this IPosts posts, System.Func<IPosts> others)")]
    [InlineData("IPosts JoinedPosts(this IPosts posts, Holder<IPosts[]> others)")]
    [InlineData("IPosts JoinedPosts(this IPosts posts, params IPosts[] others)")]
    public void Rule_PassesANameThatSaysMoreThanItsObject(string signature) =>
        Assert.Empty(
            new ReportedIds(
                new RepeatedNounRule(),
                new ArchiveFiles(
                    $$"""
                    public static class Smarts { public static {{signature}} => throw new System.Exception(); }
                    """
                )
            )
        );

    [Fact]
    public void Rule_PassesAMethodThatExtendsNothing() =>
        Assert.Empty(
            new ReportedIds(
                new RepeatedNounRule(),
                new ArchiveFiles(
                    $$"""
                    public static class Smarts { public static IPosts CachedPosts(IPosts posts) => posts; }
                    """
                )
            )
        );
}
