using Microsoft.CodeAnalysis;
using Snippers.Flow;
using Xunit;

namespace Snippers.Tests.Flow;

public sealed class UnreadResultRuleTests
{
    [Theory]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { Paid(); } private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() => Paid(); private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { _ = Paid(); } private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public async Task Pay() { await Paid(); } private Task<int> Paid() => Task.FromResult(1); }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public Task Pay() => Paid(); private Task<int> Paid() => Task.FromResult(1); }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { Paid(); Paid(); } private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { Paid(1); } private T Paid<T>(T number) => number; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public class Nested { public void Pay() { Paid(); } } private static int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public System.Action Pay() => () => Paid(); private int Paid() => 1; }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP3003_UnreadResult"],
            new ReportedIds(new UnreadResultRule(), snippet)
        );

    [Theory]
    [InlineData("using System.Threading.Tasks; public class Orders { public int Pay() => Paid(); private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public int Pay() { Paid(); return Paid(); } private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { Paid(); } private void Paid() { } }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public async Task Pay() { await Paid(); } private Task Paid() => Task.CompletedTask; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public async Task<int> Pay() => await Paid(); private Task<int> Paid() => Task.FromResult(1); }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public System.Func<int> Pay() => Paid; private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { private int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public void Pay() { Paid(); } public int Paid() => 1; }")]
    [InlineData("using System.Threading.Tasks; public class Orders { public class Nested { public int Pay() => Paid(); } public void Pay() { Paid(); } private static int Paid() => 1; }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new UnreadResultRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new UnreadResultRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
