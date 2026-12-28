using Microsoft.CodeAnalysis;
using Snippers.Flow;
using Xunit;

namespace Snippers.Tests.Flow;

public sealed class SingleUseLocalRuleTests
{
    [Theory]
    [InlineData("public class Invoice { public int Total() { var net = 36; return net; } }")]
    [InlineData("public class Invoice { public int Total() { int net = 36; return net + 1; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { if (paid) { var net = 36; return net; } return 0; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; return counted + 1; } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { var all = parts; foreach (var part in all) return part; return 0; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { var net = 36; return paid ? net : 0; } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { var first = parts[0]; return Sum(first); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = Sum(1); return Sum(net, Sum(2)); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = new int[3]; return Sum(Sum(1), net.Length); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public string Total() { var net = Sum(1); return $\"{net}\"; } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; System.Func<int> tax = () => Sum(1); return net + tax() + tax(); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total(int kind) { switch (kind) { case 1: var net = Sum(1); return Sum(net); default: return 0; } } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public bool Total(int net) { var old = net; return Taxed(ref net, old); } private static bool Taxed(ref int net, int old) => ++net > old; }")]
    [InlineData("public class Invoice { public (bool, int, int) Total(string text, int net) { var old = net; return (int.TryParse(text, out var tax), old, tax); } }")]
    [InlineData("public class Invoice { public string Total() { var net = new System.Text.StringBuilder(); return net.ToString(); } }")]
    public void Rule_ReportsALocalThatCouldBeWrittenWhereItIsRead(string snippet) =>
        Assert.Equal(
            ["SNIP3002_SingleUseLocal"],
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachOfTwoLocals() =>
        Assert.Equal(
            ["SNIP3002_SingleUseLocal", "SNIP3002_SingleUseLocal"],
            new ReportedIds(
                new SingleUseLocalRule(),
                "public class Invoice { public int Total() { var net = 36; var tax = 12; return net * tax; } }"
            )
        );

    [Theory]
    [InlineData("public class Invoice { public System.Func<int> Total() { var net = 36; return () => net; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { var net = 36; if (paid) { System.Console.WriteLine(); return net; } return 0; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; try { return net; } finally { } } }")]
    [InlineData("public class Invoice { public int Total(int[] all) { var net = 36; foreach (var part in all) return net; return 0; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; System.Console.WriteLine(); return net; } }")]
    [InlineData("public class Invoice { public int Total(object gate) { var net = 36; lock (gate) return net; } }")]
    [InlineData("public class Counts { } public class Net(Counts counts) { public Counts Counts { get; } = counts; } public class Invoice { public Net Total(Counts counts) { var net = new Net(counts); System.Console.WriteLine(); return net; } }")]
    [InlineData("public class Invoice { public object Total() { var parts = new System.Collections.Generic.List<int>(); System.Console.WriteLine(); return parts.ToString()!; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var sum = net + 1; System.Console.WriteLine(); if (net > 2) { System.Console.WriteLine(); return sum; } return 0; } }")]
    public void Rule_ReportsALocalWithOtherCodeAheadOfItsRead(string snippet) =>
        Assert.Equal(
            ["SNIP3002_SingleUseLocal"],
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Counts { } public class Net(Counts counts) { public Counts Counts { get; } = counts; } public class Invoice { public System.Func<Net> Total(Counts counts) { var net = new Net(counts); return () => net; } }")]
    [InlineData("public class Counts { } public class Net(Counts counts) { public Counts Counts { get; } = counts; } public class Invoice { public void Total(Counts counts, int[] parts) { var net = new Net(counts); foreach (var part in parts) System.Console.WriteLine(net); } }")]
    [InlineData("public class Invoice { public System.IO.Stream Total(string path) { var stream = new System.IO.FileStream(path, System.IO.FileMode.Create); System.Console.WriteLine(); return stream; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var old = net; System.Console.WriteLine(); net = 2; return old; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var old = net; System.Console.WriteLine(); net++; return old; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var old = net; System.Console.WriteLine(); Add(ref net); return old; } private static void Add(ref int net) => ++net; }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.List<int> parts) { var old = parts.Count; parts.Clear(); return old; } }")]
    public void Rule_PassesALocalThatOtherCodeCouldChange(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Invoice { public int Total() { var net = 36; return net + net; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; net = 37; return net; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; return 1; } }")]
    [InlineData("public class Invoice { public int Total() { const int NET = 36; return NET; } }")]
    [InlineData("public class Invoice { public long Total() { using var stream = new System.IO.MemoryStream(); return stream.Length; } }")]
    [InlineData("public class Invoice { public int Total(string text) { int.TryParse(text, out var net); return net; } }")]
    [InlineData("public class Invoice { public int Total() { var total = 0; foreach (var part in new[] { 1, 2 }) total += part; return total; } }")]
    [InlineData("public class Invoice { public int Total() { var given = 36; Set(ref given); return 0; } private static void Set(ref int net) { } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; return counted + await net; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; var tax = await net; return counted * tax + tax; } }")]
    [InlineData("public class Invoice { public object Total() { object net = 36; return Shown(net); } private static object Shown<T>(T value) => value!; }")]
    [InlineData("public class Invoice { public System.Func<int> Total() { System.Func<int> net = () => 36; return net; } }")]
    public void Rule_PassesALocalThatCannotBeWrittenWhereItIsRead(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Invoice { public string Total() { var net = 36; return nameof(net); } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { ref var first = ref parts[0]; return first; } }")]
    [InlineData("public class Invoice { public int Total() { var net = () => 36; return net(); } }")]
    [InlineData("public class Invoice { public object Total() { var rate = (int total) => total; return rate; } }")]
    [InlineData("public class Invoice { public string Total() { var net = string.Concat(\"net\", 1); return $\"{net}\"; } }")]
    [InlineData("public class Invoice { public int Total(string text) { var valid = int.TryParse(text, out var net); return valid ? net : 0; } }")]
    [InlineData("public class Invoice { public int Total(int kind) { switch (kind) { case 1: var net = Sum(1); return Sum(net); default: net = 2; return net; } } private static int Sum(params int[] parts) => parts.Length; }")]
    public void Rule_PassesALocalWhosePlaceNeedsAVariable(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Invoice { public (int, System.TimeSpan) Total() { var watch = System.Diagnostics.Stopwatch.StartNew(); var net = Sum(1); return (net + net, watch.Elapsed); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var count = parts.Count; return parts.Pop() + count; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total() { var net = Read(); return await Read() + await net; } private static System.Threading.Tasks.Task<int> Read() => System.Threading.Tasks.Task.FromResult(1); }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); if (parts.Count > 0) return last; return 0; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); return parts.Count switch { 0 => last, _ => 0 }; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); if (parts.Count > 0) return 0; else return last; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); return parts.Count > 0 ? last : 0; } }")]
    [InlineData("public class Invoice { public bool Total(System.Collections.Generic.HashSet<int> parts, bool paid) { var removed = parts.Remove(1); return paid && removed; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var old = net; return net++ + old; } }")]
    [InlineData("public class Invoice { private int total; public async System.Threading.Tasks.Task Add(System.Threading.Tasks.Task<int> net) { var counted = await net; total += counted; } }")]
    [InlineData("public struct Counter { private int count; public int Next() => ++count; } public class Invoice { private Counter counter; public int Total() { var copy = counter; return copy.Next(); } }")]
    [InlineData("public class Invoice { public (int, int) Total(int net) { var old = net; return (Taxed(ref net), old); } private static int Taxed(ref int net) => ++net; }")]
    [InlineData("public class Invoice { public (bool, int) Total(string text, int net) { var old = net; return (int.TryParse(text, out net), old); } }")]
    [InlineData("public class Invoice { public (Page, int) Total(int net) { var old = net; return (new Page(ref net), old); } } public class Page { public Page(ref int number) => ++number; }")]
    [InlineData("public class Invoice { public (bool, System.IO.Stream) Total(string path) { var stream = new System.IO.FileStream(path, System.IO.FileMode.Create); return (System.IO.File.Exists(path), stream); } }")]
    [InlineData("public class Invoice { public (bool, System.IO.FileStream) Total(string path) { System.IO.FileStream stream = new(path, System.IO.FileMode.Create); return (System.IO.File.Exists(path), stream); } }")]
    public void Rule_PassesALocalWhoseValueWouldChangeElsewhere(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish) && HasEnd(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static bool HasDays(Wish wish) => wish.First <= wish.Last; private static bool HasEnd(Wish wish) => wish.Last is > 0 and <= 9; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = wish.First < 2; var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last);  }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static bool HasDays(Wish wish) { var days = wish.Last - wish.First; return IsPositive(days); } private static bool IsPositive(int days) => days > 0; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { bool HasDays(Wish asked) => asked.First <= asked.Last; var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last);  }")]
    [InlineData("public class Net { public int Sum { get; init; } } public class Plan { public (int, int) Total(Net net) { var sum = net.Sum; return (Next(), sum); } private static int Next() => System.Environment.TickCount; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public bool Total(Wish wish, bool open) { var valid = HasDays(wish); return open && valid; } private static bool HasDays(Wish wish) => wish.First <= wish.Last; }")]
    public void Rule_ReportsALocalWhoseValueStaysTheSame(string snippet) =>
        Assert.Contains(
            "SNIP3002_SingleUseLocal",
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private int asked; private bool HasDays(Wish wish) => ++asked > wish.First; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private int asked; private bool HasDays(Wish wish) => asked > wish.First; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static bool HasDays(Wish wish) => System.Environment.TickCount > wish.First; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static bool HasDays(Wish wish) => wish.First > 0 ? true : throw new System.Exception(); }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static bool HasDays(Wish wish) => wish.First > 0 && HasDays(wish); }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(bool, int)> Total(Wish wish) { var valid = HasDays(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); public virtual bool HasDays(Wish wish) => wish.First > 0; }")]
    [InlineData("public sealed record Wish(int First, int Last); public class Plan { public async System.Threading.Tasks.Task<(System.Collections.Generic.IEnumerable<int>, int)> Total(Wish wish) { var valid = Days(wish); var peak = await Peak(wish); return (valid, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(Wish wish) => System.Threading.Tasks.Task.FromResult(wish.Last); private static System.Collections.Generic.IEnumerable<int> Days(Wish wish) { yield return wish.First; } }")]
    [InlineData("public class Plan { public async System.Threading.Tasks.Task<(int, int)> Total(int[] parts) { var first = First(parts); var peak = await Peak(); return (first, peak + peak); } private static System.Threading.Tasks.Task<int> Peak() => System.Threading.Tasks.Task.FromResult(1); private static int First(int[] parts) { foreach (var part in parts) return part; return 0; } }")]
    [InlineData("public class Net { public int Sum { get; set; } } public class Plan { public (int, int) Total(Net net) { var sum = net.Sum; return (Next(), sum); } private static int Next() => System.Environment.TickCount; }")]
    [InlineData("public class Net { public int Sum => System.Environment.TickCount; } public class Plan { public (int, int) Total(Net net) { var sum = net.Sum; return (Next(), sum); } private static int Next() => System.Environment.TickCount; }")]
    [InlineData("public class Plan { public async System.Threading.Tasks.Task<(int, int)> Total(int net) { var old = net; var peak = await Peak(++net); return (old, peak + peak); } private static System.Threading.Tasks.Task<int> Peak(int net) => System.Threading.Tasks.Task.FromResult(net); }")]
    public void Rule_PassesALocalWhoseValueCouldDiffer(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Fact]
    public void Rule_PassesALocalThatAnotherBuildReadsToo() =>
        Assert.Empty(
            new ReportedIds(
                new SingleUseLocalRule(),
                """
                public class Invoice
                {
                    public int Total()
                    {
                        var net = 36;
                #if DRAFT
                        System.Console.WriteLine(net);
                #endif
                        return net;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_NamesTheLocal() =>
        Assert.Equal(
            "'net' is read once. Write its value where it is read.",
            new ReportedDiagnostics(
                new SingleUseLocalRule(),
                "public class Invoice { public int Total() { var net = 36; return net; } }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new SingleUseLocalRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
