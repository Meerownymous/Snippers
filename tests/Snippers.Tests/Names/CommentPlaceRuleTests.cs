using Microsoft.CodeAnalysis;
using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class CommentPlaceRuleTests
{
    [Theory]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\nprivate int Count() => 1;\n}")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\npublic int Count() => 1;\n}")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\nprivate readonly int count = 1;\n}")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\nprivate const int COUNT = 1;\n}")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\npublic int Count => 1;\n}")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\npublic Orders() { }\n}")]
    [InlineData("public static class Orders {\n/// <summary>Said.</summary>\npublic static int Count(int number) => number;\n}")]
    [InlineData("public class Orders { public void Pay() {\n/// <summary>Said.</summary>\nvoid Run() { }\n} }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP4011_CommentPlace"],
            new ReportedIds(new CommentPlaceRule(), snippet)
        );

    [Theory]
    [InlineData("/// <summary>Said.</summary>\npublic class Orders { }")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\nprivate sealed class Nested { } }")]
    [InlineData("public interface IOrders {\n/// <summary>Said.</summary>\nint Count(); }")]
    [InlineData("public static class Orders {\n/// <summary>Said.</summary>\npublic static int Count(this int number) => number; }")]
    [InlineData("public class Orders(int count) {\n/// <summary>Said.</summary>\npublic Orders() : this(1) { } }")]
    [InlineData("public class Orders { public Orders() { }\n/// <summary>Said.</summary>\npublic Orders(int count) { } }")]
    [InlineData("public partial class Orders {\n/// <summary>Said.</summary>\npublic Orders() { } }")]
    [InlineData("public record Order {\n/// <summary>Said.</summary>\npublic int Count { get; init; } }")]
    [InlineData("public enum Payment {\n/// <summary>Said.</summary>\nOpen }")]
    [InlineData("public class Orders {\n// Said.\nprivate int Count() => 1; }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new CommentPlaceRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new CommentPlaceRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
