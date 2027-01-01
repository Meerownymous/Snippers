using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class ForwardingLambdaRuleTests
{
    [Theory]
    [InlineData("id => Trimmed(text, id)", "string Trimmed(string text, int id) => text.Trim() + id;")]
    [InlineData("id => { return Trimmed(text, id); }", "string Trimmed(string text, int id) { return text.Trim() + id; }")]
    [InlineData("(int id) => Trimmed(text.Length, 3)", "string Trimmed(int length, int limit) => $\"{length + limit}\";")]
    [InlineData("(int id) => Trimmed()", "string Trimmed(int limit = 3) => $\"{limit}\";")]
    [InlineData("id => Trimmed(text, id)", "Task<string> Trimmed(string text, int id) => Task.FromResult(text + id);")]
    [InlineData("async id => await Trimmed(id)", "async Task<string> Trimmed(int id) { await Task.Yield(); return $\"{id}\"; }")]
    [InlineData("id => Remove(id)", "void Remove(int id) => Console.WriteLine(id);")]
    [InlineData("id => { Remove(id); }", "void Remove(int id) => Console.WriteLine(id);")]
    [InlineData("id => Length(text)", "string Length(string text) => $\"{text.Length}\";")]
    [InlineData("id => Trimmed(id)", "string Trimmed(int id) => Trimmed($\"{id}\"); private static string Trimmed(string text) => text.Trim();")]
    [InlineData("async id => await Trimmed(id).ConfigureAwait(false)", "async Task<string> Trimmed(int id) { await Task.Yield(); return $\"{id}\"; }")]
    [InlineData("Trimmed", "string Trimmed(int id) => $\"{id}\";")]
    [InlineData("new Func<int, string>(Trimmed)", "string Trimmed(int id) => $\"{id}\";")]
    [InlineData("delegate(int id) { return Trimmed(id); }", "string Trimmed(int id) => $\"{id}\";")]
    public void Rule_ReportsALambdaThatOnlyCallsAPrivateMethod(string lambda, string method) =>
        Assert.Equal(
            ["SNIP1039_ForwardingLambda"],
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class TrimmedPosts(string text) : PostsEnvelope({{lambda}}) { private static {{method}} }
                    """
                )
            )
        );

    [Fact]
    public void Rule_ReportsALambdaInAConstructorWithABody() =>
        Assert.Equal(
            ["SNIP1039_ForwardingLambda"],
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class TrimmedPosts : PostsEnvelope
                    {
                        public TrimmedPosts(string text) : base(id => Trimmed(text, id)) { }
                        private static string Trimmed(string text, int id) => text.Trim() + id;
                    }
                    """
                )
            )
        );

    [Fact]
    public void Rule_ReportsTheOnlyLambdaBesideAnotherArgument() =>
        Assert.Equal(
            ["SNIP1039_ForwardingLambda"],
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    """
                    public sealed class TrimmedPosts(PostsEnvelope inner) : PostsEnvelope(inner, id => Trimmed(id)) { private static string Trimmed(int id) => $"{id}"; }
                    """
                )
            )
        );

    [Theory]
    [InlineData("id => Read(id), id => Remove(id)")]
    [InlineData("id => Read(id), Remove")]
    [InlineData("Read, Remove")]
    public void Rule_PassesAFunctionForEachOfSeveralMembers(string functions) =>
        Assert.Empty(
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class FilePosts() : PostsEnvelope({{functions}})
                    {
                        private static string Read(int id) => $"{id}";
                        private static void Remove(int id) => Console.WriteLine(id);
                    }
                    """
                )
            )
        );

    [Theory]
    [InlineData("id => text.Trim() + id", "")]
    [InlineData("id => Trimmed(text) + id", "private static string Trimmed(string text) => text.Trim();")]
    [InlineData("id => Trimmed(text.Trim(), id)", "private static string Trimmed(string text, int id) => text + id;")]
    [InlineData("id => Trimmed(text, id + 1)", "private static string Trimmed(string text, int id) => text + id;")]
    [InlineData("async id => { await Task.Yield(); return Trimmed(text); }", "private static string Trimmed(string text) => text.Trim();")]
    [InlineData("async id => (await Trimmed(text)).Trim()", "private static Task<string> Trimmed(string text) => Task.FromResult(text);")]
    [InlineData("id => Trimmed(text[0])", "private static string Trimmed(char letter) => $\"{letter}\";")]
    [InlineData("id => Trimmed((long)id)", "private static string Trimmed(long id) => $\"{id}\";")]
    [InlineData("id => Trimmed(new[] { id })", "private static string Trimmed(int[] ids) => $\"{ids}\";")]
    [InlineData("Shared", "public static string Shared(int id) => $\"{id}\";")]
    [InlineData("id => Shared(text)", "public static string Shared(string text) => text.Trim();")]
    [InlineData("id => string.Concat(text)", "")]
    [InlineData("id => text", "")]
    public void Rule_PassesALambdaThatDoesMoreThanCallAPrivateMethod(string lambda, string method) =>
        Assert.Empty(
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class TrimmedPosts(string text) : PostsEnvelope({{lambda}}) { {{method}} }
                    """
                )
            )
        );

    [Theory]
    [InlineData("id => Trimmed(id)", "string Trimmed(int id) => id > 0 ? Trimmed(id - 1) : string.Empty;")]
    [InlineData("id => Trimmed(id)", "string Trimmed(int id) => $\"{id}\"; public string First() => Trimmed(1);")]
    [InlineData("id => Trimmed(id)", "string Trimmed<T>(T id) => $\"{id}\";")]
    [InlineData("Trimmed", "string Trimmed(int id) => $\"{id}\"; public string First() => Trimmed(1);")]
    [InlineData("id => Trimmed(id)", "string Trimmed(int id) => $\"{id}\"; private sealed class First { public string Text() => Trimmed(1); }")]
    [InlineData("id => Trimmed(id)", "string Trimmed(int id) => $\"{id}\"; public string Name() => nameof(Trimmed);")]
    [InlineData("Ids", "IEnumerable<int> Ids() { yield return 3; }")]
    [InlineData("() => Ids(3)", "IEnumerable<int> Ids(int count) { yield return count; }")]
    public void Rule_PassesAMethodThatALambdaCannotReplace(string lambda, string method) =>
        Assert.Empty(
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class TrimmedPosts() : PostsEnvelope({{lambda}}) { private static {{method}} }
                    """
                )
            )
        );

    [Fact]
    public void Rule_PassesAMethodThatAnotherPartOfTheClassCalls() =>
        Assert.Empty(
            new ReportedIds(
                new ForwardingLambdaRule(),
                [
                    .. new PostsEnvelopeFiles(
                        "public sealed partial class TrimmedPosts() : PostsEnvelope(id => Trimmed(id)) { private static string Trimmed(int id) => $\"{id}\"; }"
                    ),
                    CSharpSyntaxTree.ParseText("public sealed partial class TrimmedPosts { public string First() => Trimmed(1); }")
                ]
            )
        );

    [Fact]
    public void Rule_PassesAMethodThatAGeneratorWrites() =>
        Assert.Empty(
            new ReportedIds(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed partial class TrimmedPosts() : PostsEnvelope(id => Trimmed(id)) { private static partial string Trimmed(int id); }
                    public sealed partial class TrimmedPosts { private static partial string Trimmed(int id) => $"{id}"; }
                    """
                )
            )
        );

    [Theory]
    [InlineData("public sealed class TrimmedPosts() : PostsBase(id => Trimmed(id)) { private static string Trimmed(int id) => $\"{id}\"; }")]
    [InlineData("public sealed class TrimmedPosts(string text) : PostsEnvelope(id => text) { public TrimmedPosts() : this(Trimmed(1)) { } private static string Trimmed(int id) => $\"{id}\"; }")]
    [InlineData("public sealed class TrimmedPosts() : PostsEnvelope(new Func<int, string>[] { id => Trimmed(id) }[0]) { private static string Trimmed(int id) => $\"{id}\"; }")]
    public void Rule_PassesALambdaThatNoEnvelopeTakes(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ForwardingLambdaRule(), new PostsEnvelopeFiles(snippet))
        );

    [Fact]
    public void Rule_NamesTheMethod() =>
        Assert.StartsWith(
            "The main logic is in 'Trimmed'.",
            new ReportedDiagnostics(
                new ForwardingLambdaRule(),
                new PostsEnvelopeFiles(
                    $$"""
                    public sealed class TrimmedPosts() : PostsEnvelope(id => Trimmed(id)) { private static string Trimmed(int id) => $"{id}"; }
                    """
                )
            ).Single()
                .GetMessage()
        );
}
