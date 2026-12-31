using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class RepeatedNounRuleTests
{
    [Theory]
    [InlineData("IArchive<int> MappedArchive<T>(this IArchive<T> archive, System.Func<T, int> detailsAsMapped)", "Mapped")]
    [InlineData("IUseCase RetryingUseCase(this IUseCase useCase)", "Retrying")]
    [InlineData("IPosts CachedPosts(this PagedPosts posts, int pages)", "Cached")]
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
    [InlineData("ISeedLink SeedLink(this ISeed seed)")]
    [InlineData("int PostsCount(this IPosts posts)")]
    [InlineData("int[] CountedPosts(this IPosts posts)")]
    [InlineData("string FirstPosts(this IPosts posts)")]
    [InlineData("IPosts Posts(this IPosts posts)")]
    [InlineData("IUseCase UseCase(this IUseCase useCase)")]
    [InlineData("IPosts FirstPost(this IPosts posts)")]
    [InlineData("IPosts Reposts(this IPosts posts)")]
    [InlineData("PagedPosts ShowingDraftPosts(this PagedPosts posts)")]
    [InlineData("string TrimmedString(this string text)")]
    [InlineData("IPosts AsPosts(this PagedPosts posts)")]
    [InlineData("IPosts WithoutPosts(this IPosts posts, int id)")]
    [InlineData("IPosts JoinedPosts(this IPosts posts, IPosts others)")]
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
