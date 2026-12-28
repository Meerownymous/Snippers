using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class MutableStateRuleTests
{
    [Theory]
    [InlineData("public class Orders { private int count; }")]
    [InlineData("public class Orders { public int count; }")]
    [InlineData("public struct Orders { private int count; }")]
    [InlineData("public class Orders(int count) { public int Next() => count++; }")]
    [InlineData("public class Orders(int count) { public void Raise() { count += 1; } }")]
    [InlineData("public class Orders(int count) { public void Raise() { count = 1; } }")]
    [InlineData("public class Orders(int count) { public void Raise() { (count, _) = (1, 2); } }")]
    [InlineData("public class Orders(string count) { public void Raise() { int.TryParse(\"1\", out var number); Fill(out count); } private void Fill(out string text) => text = \"\"; }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP1030_MutableState"],
            new ReportedIds(new MutableStateRule(), snippet)
        );

    [Theory]
    [InlineData("public class Orders { private readonly int count; }")]
    [InlineData("public class Orders { private const int COUNT = 1; }")]
    [InlineData("public class Orders { private static int count; }")]
    [InlineData("public ref struct Orders { private int count; }")]
    [InlineData("public class Orders { private readonly int count; public Orders(int count) { count = 2; this.count = count; } }")]
    [InlineData("public class Orders(int count) { public int Next() => count + 1; }")]
    [InlineData("public class Orders { public int Next(int count) => count++; }")]
    [InlineData("public class Orders { private int Count { get; } }")]
    [InlineData("public enum Payment { Open }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new MutableStateRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new MutableStateRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
