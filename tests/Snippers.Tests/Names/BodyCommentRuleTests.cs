using Microsoft.CodeAnalysis;
using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class BodyCommentRuleTests
{
    [Theory]
    [InlineData("public class Orders { public int Count() {\n// Said.\nreturn 1; } }")]
    [InlineData("public class Orders { public int Count() {\n// Said.\n// Twice.\nreturn 1; } }")]
    [InlineData("public class Orders { public int Count() { return 1; // Said.\n} }")]
    [InlineData("public class Orders { public int Count() { return /* Said. */ 1; } }")]
    [InlineData("public class Orders {\n// Said.\nprivate int Count() => 1; }")]
    [InlineData("public class Orders { public int Count() { return 1;\n// Said.\n} }")]
    [InlineData("public class Orders { private class Nested {\n// Said.\nprivate int Count() => 1; } }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP4012_BodyComment"],
            new ReportedIds(new BodyCommentRule(), snippet)
        );

    [Theory]
    [InlineData("// Said.\npublic class Orders { }")]
    [InlineData("public class Orders {\n// Said.\nprivate class Nested { } }")]
    [InlineData("public interface IOrders {\n// Said.\nint Count(); }")]
    [InlineData("public class Orders { public int Count() {\n// The API asks for it.\n#pragma warning disable CS0618\nreturn 1; } }")]
    [InlineData("public class Orders {\n/// <summary>Said.</summary>\nprivate int Count() => 1; }")]
    [InlineData("public class Orders { }\n// Said.")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BodyCommentRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new BodyCommentRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
