using Microsoft.CodeAnalysis;
using Strictify.Flow;
using Xunit;

namespace Strictify.Tests.Flow;

public sealed class SingleAwaitRuleTests
{
    [Theory]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() => await Next(await Next(1)); }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() => await Next(1) + await Next(2); }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() { var sum = await Next(1) + await Next(2); return sum; } }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() => await Next(1) > 1 ? await Next(2) : 3; }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task Sum() { if (await Next(1) > 1 && await Next(2) > 1) { } } }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["STRICT3004"],
            new ReportedIds(new SingleAwaitRule(), snippet)
        );

    [Theory]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() => await Next(1); }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() { var first = await Next(1); return await Next(first); } }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum(bool open) => open ? await Next(1) : await Next(2); }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum(int count) => count switch { 1 => await Next(1), _ => await Next(2) }; }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task<int> Sum() => await Task.Run(async () => await Next(1)); }")]
    [InlineData("using System; using System.Threading.Tasks; public class Orders { private Task<int> Next(int number) => Task.FromResult(number); public async Task Sum() { int first = await Next(1), second = await Next(2); } }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleAwaitRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new SingleAwaitRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
