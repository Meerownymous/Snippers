using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class CopiedBodyRuleTests
{
    [Theory]
    [InlineData("int[] prices, int limit", "foreach (var price in prices) { if (price > limit) Console.WriteLine($\"{price} > {limit}\"); } return prices.Length;")]
    [InlineData("int[] amounts, int limit", "foreach (var price in amounts) { if (price > limit) Console.WriteLine($\"{price} > {limit}\"); } return amounts.Length;")]
    [InlineData("int[] prices, int highest", "foreach (var price in prices) { if (price > highest) Console.WriteLine($\"{price} > {highest}\"); } return prices.Length;")]
    [InlineData("int[] prices, int limit", "foreach (var amount in prices) { if (amount > limit) Console.WriteLine($\"{amount} > {limit}\"); } return prices.Length;")]
    [InlineData("int[] limit, int prices", "foreach (var price in limit) { if (price > prices) Console.WriteLine($\"{price} > {prices}\"); } return limit.Length;")]
    [InlineData("int limit, int[] prices", "foreach (var price in prices) { if (price > limit) Console.WriteLine($\"{price} > {limit}\"); } return prices.Length;")]
    [InlineData("int[] prices, int limit, string unused", "foreach (var price in prices) { if (price > limit) Console.WriteLine($\"{price} > {limit}\"); } return prices.Length;")]
    [InlineData("int[] prices, int limit", "/* logs */ foreach (var price in prices)\n{\n if (price > limit)\n Console.WriteLine($\"{price} > {limit}\");\n}\n// done\nreturn prices.Length;")]
    public void Rule_ReportsACopyInAnyWording(string parameters, string body) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                public sealed class CardPayment
                {
                    public int Noted(int[] prices, int limit)
                    {
                        foreach (var price in prices) { if (price > limit) Console.WriteLine($"{price} > {limit}"); } return prices.Length;
                    }
                }
                public sealed class GiftPayment { private static int Written({{parameters}}) { {{body}} } }
                """
            )
        );

    [Theory]
    [InlineData("var total = net * 100; var rest = tax * 100; for (var step = 0; step < 9; step++) total -= rest; return total - rest;", "var sum = net * 100; var other = tax * 100; for (var round = 0; round < 9; round++) sum -= other; return sum - other;")]
    [InlineData("Func<int, int> doubled = amount => amount * 2; int Halved(int amount) => amount / 2; return doubled(net) + Halved(tax) + doubled(tax) + 1;", "Func<int, int> twice = x => x * 2; int Half(int y) => y / 2; return twice(net) + Half(tax) + twice(tax) + 1;")]
    [InlineData("T Given<T>(T amount) => amount; return Given<int>(amount: net) + Given(amount: tax) + Given(net) + Given(tax) + 1;", "TAny Same<TAny>(TAny x) => x; return Same<int>(x: net) + Same(x: tax) + Same(net) + Same(tax) + 1;")]
    [InlineData("object boxed = net; if (boxed is int amount && amount > 3) return amount * tax; return boxed is string text ? text.Length : 0;", "object any = net; if (any is int found && found > 3) return found * tax; return any is string word ? word.Length : 0;")]
    [InlineData("var pair = (net, tax); var (first, second) = pair; return pair.net * 2 + pair.tax * 3 + first * 4 + second * 5;", "var both = (net, tax); var (left, right) = both; return both.net * 2 + both.tax * 3 + left * 4 + right * 5;")]
    [InlineData("try { return int.Parse($\"{net}\") + int.Parse($\"{tax}\"); } catch (FormatException fault) { throw new InvalidOperationException(nameof(net), fault); }", "try { return int.Parse($\"{net}\") + int.Parse($\"{tax}\"); } catch (FormatException broken) { throw new InvalidOperationException(nameof(net), broken); }")]
    [InlineData("return (from price in new[] { net, tax } let doubled = price * 2 where doubled > 3 orderby doubled select doubled + price).Sum();", "return (from x in new[] { net, tax } let y = x * 2 where y > 3 orderby y select y + x).Sum();")]
    [InlineData("var count = 0; again: count += net; if (count < 100) goto again; while (count > tax) { count--; } return count + net + tax;", "var sum = 0; more: sum += net; if (sum < 100) goto more; while (sum > tax) { sum--; } return sum + net + tax;")]
    [InlineData("return int.TryParse($\"{net}\", out var parsed) && parsed > 3 ? parsed * 2 : int.TryParse($\"{tax}\", out var other) ? other : 0;", "return int.TryParse($\"{net}\", out var x) && x > 3 ? x * 2 : int.TryParse($\"{tax}\", out var y) ? y : 0;")]
    public void Rule_ReportsACopyWithRenamedLocals(string body, string copy) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                using System.Linq;
                public sealed class CardPayment { private static int Due(int net, int tax) { {{body}} } }
                public sealed class GiftPayment { private static int Due(int net, int tax) { {{copy}} } }
                """
            )
        );

    [Theory]
    [InlineData("return tax - net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("return net - tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 15 + 15;")]
    [InlineData("return net - tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14L;")]
    [InlineData("return net - net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("return net - tax - 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    public void Rule_PassesAnotherCalculation(string body) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                public sealed class CardPayment { private static long Due(int net, int tax) { return net - tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } }
                public sealed class GiftPayment { private static long Due(int net, int tax) { {{body}} } }
                """
            )
        );

    [Theory]
    [InlineData("text.Trim()", "text.ToUpper()")]
    [InlineData("string.Concat(text)", "Console.Title")]
    [InlineData("Path.GetFileName(text)", "Path.GetTempPath()")]
    [InlineData("new List<int>()", "new List<long>()")]
    [InlineData("new List<string>()", "new HashSet<string>()")]
    [InlineData("first", "second")]
    [InlineData("LIMIT", "HIGHEST")]
    [InlineData("new { text }", "new { text = text }.text")]
    [InlineData("new { text }", "new { other }")]
    [InlineData("new { Name = text }", "new { Title = text }")]
    [InlineData("this", "text")]
    [InlineData("\"a b\"", "\"a  b\"")]
    public void Rule_PassesABodyWithAnotherPart(string part, string other) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                using System.Collections.Generic;
                using System.IO;
                public sealed class CardPayment
                {
                    private const int LIMIT = 3; private const int HIGHEST = 4; private readonly string first = "1"; private readonly string second = "2";
                    private void Note(string text) { var other = text; Console.WriteLine({{part}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6); }
                }
                public sealed class GiftPayment
                {
                    private const int LIMIT = 3; private const int HIGHEST = 4; private readonly string first = "1"; private readonly string second = "2";
                    private void Note(string text) { var other = text; Console.WriteLine({{other}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6); }
                }
                """
            )
        );

    [Theory]
    [InlineData("private const int LIMIT = 3;", "private const int LIMIT = 4;", "LIMIT")]
    [InlineData("private static int Limit() => 3;", "private static long Limit() => 3;", "Limit()")]
    [InlineData("private readonly int limit = 3;", "private readonly long limit = 3;", "limit")]
    [InlineData("private sealed class Limit { }", "private sealed class Limit { }", "new Limit()")]
    [InlineData("", "", "this")]
    [InlineData("", "", "string.Concat(this)")]
    [InlineData("private static int Limit() => 3;", "private static long Limit() => 3;", "$\"{Limit()}\"")]
    [InlineData("private static int Limit(int given) => 3;", "private static int Limit(long given) => 3;", "Limit(3)")]
    [InlineData("private static int Limit(int given) => 3;", "private static int Limit(in int given) => 3;", "Limit(3)")]
    [InlineData("private readonly System.Collections.Generic.List<int> limit = new();", "private readonly System.Collections.Generic.List<long> limit = new();", "$\"{limit}\"")]
    public void Rule_PassesABodyThatUsesAnotherMemberOfItsClass(string member, string other, string use) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                public sealed class CardPayment { {{member}} private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8); } }
                public sealed class GiftPayment { {{other}} private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8); } }
                """
            )
        );

    [Theory]
    [InlineData("private const int LIMIT = 3;", "private const int LIMIT = 3;", "LIMIT")]
    [InlineData("private static int Limit(int given) => 3;", "private static int Limit(int number) => 4;", "Limit(3)")]
    [InlineData("private readonly int limit = 3;", "private readonly int limit = 4;", "this.limit")]
    [InlineData("private static int Limit(int given) => 3;", "private static int Limit(int number) => 4;", "nameof(Limit)")]
    public void Rule_ReportsABodyThatUsesItsOwnClassInTheSameWay(string member, string other, string use) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                public sealed class CardPayment { {{member}} private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8); } }
                public sealed class GiftPayment { {{other}} private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8); } }
                """
            )
        );

    [Theory]
    [InlineData("string path", "path", "string file", "file")]
    [InlineData("string path", "path", "string host, string path", "path")]
    [InlineData("string host, string path", "host + path", "string first, string second", "first + second")]
    public void Rule_ReportsACopyWithRenamedConstructorParameters(string parameters, string use, string others, string otherUse) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                public sealed class CardPayment({{parameters}}) { private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9); } }
                public sealed class GiftPayment({{others}}) { private void Note(string word) { Console.WriteLine({{otherUse}}); Console.WriteLine(word.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9); } }
                """
            )
        );

    [Theory]
    [InlineData("string host, string path", "host + path", "string host, string path", "path + host")]
    [InlineData("string path", "path + text", "string path", "text + path")]
    [InlineData("string path", "path", "object path", "path")]
    public void Rule_PassesOtherConstructorParameters(string parameters, string use, string others, string otherUse) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                public sealed class CardPayment({{parameters}}) { private void Note(string text) { Console.WriteLine({{use}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9); } }
                public sealed class GiftPayment({{others}}) { private void Note(string text) { Console.WriteLine({{otherUse}}); Console.WriteLine(text.Length + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9); } }
                """
            )
        );

    [Theory]
    [InlineData("int Due(int net)", "long Due(int net)")]
    [InlineData("int Due(int net)", "int Due(long net)")]
    [InlineData("int Due(ref int net)", "int Due(int net)")]
    [InlineData("async Task<int> Due(int net)", "int Due(int net)")]
    public void Rule_PassesABodyWithAnotherSignature(string signature, string other) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System.Threading.Tasks;
                public sealed class CardPayment { private static {{signature}} { net = 1; return (int)net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12; } }
                public sealed class GiftPayment { private static {{other}} { net = 1; return (int)net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12; } }
                """
            )
        );

    [Theory]
    [InlineData("int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "int Due(int net) { return net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("void Due(int net) => Console.WriteLine(net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12);", "void Due(int net) { Console.WriteLine(net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12); }")]
    [InlineData("int Due(int net) => throw new Exception($\"{net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11}\");", "int Due(int net) { throw new Exception($\"{net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11}\"); }")]
    [InlineData("async Task Due(int net) => await Task.Delay(net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12);", "async Task Due(int net) { await Task.Delay(net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12); }")]
    [InlineData("T[] Due<T>(T net) => new T[][] { new T[] { net, net, net, net, net, net, net, net, net } }[0];", "TAny[] Due<TAny>(TAny net) => new TAny[][] { new TAny[] { net, net, net, net, net, net, net, net, net } }[0];")]
    [InlineData("int Due(int net) => net > 1 ? Due(net - 1) + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 : 0;", "int Rest(int tax) => tax > 1 ? Rest(tax - 1) + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 : 0;")]
    [InlineData("int Due(int net) => Abs(given: net) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; private static int Abs(int given) => given;", "int Due(int net) => Abs(number: net) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; private static int Abs(int number) => number;")]
    [InlineData("int Due(int net) => Math.Max(val2: net, val1: 3) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "int Due(int unused, int net) => Math.Max(val2: net, val1: 3) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("int Due(int net) => Array.ConvertAll(new[] { net }, price => price + net)[0] + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "int Due(int unused, int net) => Array.ConvertAll(new[] { net }, amount => amount + net)[0] + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("object Due(int net) => new { Price = net, Sum = 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15 };", "object Due(int tax) => new { Price = tax, Sum = 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15 };")]
    [InlineData("int Due(int net, int tax) { var pair = (net, tax); return pair.net - pair.tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }", "int Due(int first, int second) { var both = (first, second); return both.first - both.second + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("int Due((int net, int tax) pair) => pair.net - pair.tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "int Due((int first, int second) both) => both.first - both.second + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("string Due(int net) => \"\"\"\n  first\n    second\n  \"\"\" + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "string Due(int net) => \"\"\"\n      first\n        second\n      \"\"\" + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    [InlineData("object Due((int net, int tax) pair) => new { pair.net }.GetHashCode() + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;", "object Due((int net, int rest) both) => new { both.net }.GetHashCode() + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")]
    public void Rule_ReportsACopyInAnotherForm(string method, string copy) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                using System;
                using System.Threading.Tasks;
                public sealed class CardPayment { private static {{method}} }
                public sealed class GiftPayment { private static {{copy}} }
                """
            )
        );

    [Theory]
    [InlineData("1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + (-net)", 2)]
    [InlineData("1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + net", 0)]
    public void Rule_ReportsFromThirtyTokensOn(string value, int reports) =>
        Assert.Equal(
            reports,
            new ReportedIds(
                new CopiedBodyRule(),
                $$"""
                public sealed class CardPayment { private static int Due(int net) => {{value}}; }
                public sealed class GiftPayment { private static int Due(int net) { return {{value}}; } }
                """
            ).Count()
        );

    [Theory]
    [InlineData("public sealed class CardPayment { {0} } public static class Gifts { private sealed class GiftPayment { {0} } }")]
    [InlineData("public sealed class CardPayment { {0} private sealed class GiftPayment { {0} } }")]
    [InlineData("public sealed class CardPayment { {0} } public sealed class CardPayment<T> { {0} }")]
    [InlineData("public sealed record CardPayment { {0} } public struct GiftPayment { {0} }")]
    [InlineData("namespace Ram { public sealed class Payment { {0} } } namespace File { public sealed class Payment { {0} } }")]
    [InlineData("public partial class CardPayment { private partial int Due(int net); } public partial class CardPayment { private partial int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment { {0} }")]
    [InlineData("public abstract class Payment { public abstract int Due(int net); } public sealed class CardPayment : Payment { public override int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment : Payment { public override int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    public void Rule_ReportsEveryPairOfClasses(string classes) =>
        Assert.Equal(
            ["SNIP1040_CopiedBody", "SNIP1040_CopiedBody"],
            new ReportedIds(
                new CopiedBodyRule(),
                classes.Replace("{0}", "private int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")
            )
        );

    [Theory]
    [InlineData("public sealed class CardPayment { private int Due(int net) {0} private int Rest(int net) {0} private int Due(long big, int net) {0} }")]
    [InlineData("public partial class CardPayment { private int Due(int net) {0} } public partial class CardPayment { private int Rest(int net) {0} }")]
    [InlineData("public sealed class CardPayment<T> { private int Due(int net) {0} private int Rest(int net) {0} }")]
    [InlineData("public sealed class CardPayment { private int Due(int net) {0} } public sealed class GiftPayment(int net) { private int Due {0} }")]
    [InlineData("public sealed class CardPayment { private int Due(int net) {0} } [System.CodeDom.Compiler.GeneratedCode(\"\", \"\")] public sealed class GiftPayment { private int Due(int net) {0} }")]
    [InlineData("public sealed class CardPaymentTests { [Xunit.Fact] public int Due() => 1 + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPaymentTests { [Xunit.Fact] public int Due() => 1 + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("public sealed class CardPayment { private async System.Threading.Tasks.Task Due(int net) => throw new System.Exception($\"{net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15}\"); } public sealed class GiftPayment { private System.Threading.Tasks.Task Due(int net) => throw new System.Exception($\"{net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15}\"); }")]
    [InlineData("namespace Front { public static class Cuts { public static string Cut(this string text) => text; } } namespace Back { public static class Cuts { public static string Cut(this string text) => text; } } namespace Cards { using Front; public sealed class CardPayment { private string Due(string net) => net.Cut() + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } } namespace Gifts { using Back; public sealed class GiftPayment { private string Due(string net) => net.Cut() + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } }")]
    [InlineData("public sealed class CardPayment { private string Due<T>(T net) { string Name<TAny>(TAny given) => typeof(T).Name; return Name(1) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } } public sealed class GiftPayment { private string Due<T>(T net) { string Name<TAny>(TAny given) => typeof(TAny).Name; return Name(1) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } }")]
    [InlineData("public sealed class CardPayment { private string Due(int net) => $\"{new { net }}\" + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment { private string Due(int tax) => $\"{new { tax }}\" + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("public sealed class CardPayment { private int Due(int net, int tax) { var pair = (net, tax); return pair.net - pair.tax + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } } public sealed class GiftPayment { private int Due(int net, int tax) { var pair = (net, tax); return pair.tax - pair.net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } }")]
    [InlineData("public sealed class CardPayment(int count) { private int Due() { count++; return count + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } } public sealed class GiftPayment { private int Due(int count) { count++; return count + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } }")]
    [InlineData("public sealed class CardPayment { private const string NAME = null; private string Due(int net) => NAME + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment { private const string NAME = \"\"; private string Due(int net) => NAME + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("public class Prices { public int this[int net] => net; } public class Taxes { public int this[int net] => net; } public sealed class CardPayment : Prices { private int Due(int net) => base[net] + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment : Taxes { private int Due(int net) => base[net] + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    [InlineData("public sealed class CardPayment { private object Due((int net, int tax) pair) { System.Console.WriteLine(1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15); return new { pair.net, pair.tax }; } } public sealed class GiftPayment { private object Due((int tax, int net) pair) { System.Console.WriteLine(1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15); return new { pair.tax, pair.net }; } }")]
    [InlineData("public sealed class CardPayment { private string Due(int net) => \"\"\"a\"\"\" + 1 + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; } public sealed class GiftPayment { private string Due(int net) => \"\"\"a + 1\"\"\" + net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }")]
    public void Rule_PassesWhatIsNoCopyOfAnotherClass(string classes) =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                classes.Replace("{0}", "=> net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;")
            )
        );

    [Fact]
    public void Rule_PassesCallsOfTwoFileLocalClasses() =>
        Assert.Empty(
            new ReportedIds(
                new CopiedBodyRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        "file static class Tax { public static int Of(int net) => net + 1; } public sealed class CardPayment { private int Due(int net) => Tax.Of(net) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "CardPayment.cs"
                    ),
                    CSharpSyntaxTree.ParseText(
                        "file static class Tax { public static int Of(int net) => net - 1; } public sealed class GiftPayment { private int Due(int net) => Tax.Of(net) + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "GiftPayment.cs"
                    )
                ]
            )
        );

    [Fact]
    public void Rule_PassesAMethodWithAGeneratedTwin() =>
        Assert.Empty(
            new ReportedDiagnostics(
                new CopiedBodyRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        "public sealed class CardPayment { private int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "CardPayment.cs"
                    ),
                    CSharpSyntaxTree.ParseText(
                        "public sealed class GiftPayment { private int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "GiftPayment.g.cs"
                    )
                ]
            )
        );

    [Fact]
    public void Rule_NamesAnotherClassBesideACopyInTheSameClass() =>
        Assert.Equal(
            [
                "'Due' has the same body as 'GiftPayment.Open(int)'. Move the body into a class of its own that both classes take.",
                "'Open' has the same body as 'CardPayment.Due(int)'. Move the body into a class of its own that both classes take.",
                "'Rest' has the same body as 'GiftPayment.Open(int)'. Move the body into a class of its own that both classes take."
            ],
            new ReportedDiagnostics(
                new CopiedBodyRule(),
                """
                public sealed class CardPayment
                {
                    private int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;
                    private int Rest(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15;
                }
                public sealed class GiftPayment { private int Open(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }
                """
            ).Select(diagnostic => diagnostic.GetMessage())
                .Order()
        );

    [Fact]
    public void Rule_NamesTheFirstOtherClassAtEachCopy() =>
        Assert.Equal(
            [
                "A.cs 'Due' has the same body as 'Shop.GiftPayment.Rest(int)'. Move the body into a class of its own that both classes take.",
                "B.cs 'Rest' has the same body as 'Shop.CardPayment.Due(int)'. Move the body into a class of its own that both classes take.",
                "C.cs 'Open' has the same body as 'Shop.CardPayment.Due(int)'. Move the body into a class of its own that both classes take."
            ],
            new ReportedDiagnostics(
                new CopiedBodyRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        "namespace Shop; public sealed class CashPayment { private int Open(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "C.cs"
                    ),
                    CSharpSyntaxTree.ParseText(
                        "namespace Shop; public sealed class CardPayment { private int Due(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "A.cs"
                    ),
                    CSharpSyntaxTree.ParseText(
                        "namespace Shop; public sealed class GiftPayment { private int Rest(int net) => net + 1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 + 10 + 11 + 12 + 13 + 14 + 15; }",
                        path: "B.cs"
                    )
                ]
            ).Select(diagnostic => $"{diagnostic.Location.GetLineSpan().Path} {diagnostic.GetMessage()}")
                .Order()
        );
}
