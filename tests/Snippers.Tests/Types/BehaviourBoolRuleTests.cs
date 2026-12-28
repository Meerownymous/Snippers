using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class BehaviourBoolRuleTests
{
    [Theory]
    [InlineData("public class Export(bool zipped) { public int Size() => zipped ? 1 : 2; }")]
    [InlineData("public class Export(bool zipped) { public int Size() => !zipped ? 1 : 2; }")]
    [InlineData("public class Export(bool zipped) { public void Run() { if (zipped) System.Console.WriteLine(); } }")]
    [InlineData("public class Export { private readonly bool zipped; public Export(bool zipped) { this.zipped = zipped; } public int Size() => zipped ? 1 : 2; }")]
    [InlineData("public class Export { public Export(bool zipped) { if ((zipped)) System.Console.WriteLine(); } }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP1031_BehaviourBool"],
            new ReportedIds(new BehaviourBoolRule(), snippet)
        );

    [Theory]
    [InlineData("public class Export(bool zipped) { public bool IsZipped() => zipped; }")]
    [InlineData("public class Export(bool open, int total) { public int Size() => open && total > 1 ? 1 : 2; }")]
    [InlineData("public class Export { public int Size(bool zipped) => zipped ? 1 : 2; }")]
    [InlineData("public class Export(int count) { public int Size() => count > 1 ? 1 : 2; }")]
    [InlineData("public record Export(bool Zipped) { public int Size() => Zipped ? 1 : 2; }")]
    [InlineData("public class Export { private bool hasRun; public int Size() { hasRun = !hasRun; return hasRun ? 1 : 2; } }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BehaviourBoolRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new BehaviourBoolRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
