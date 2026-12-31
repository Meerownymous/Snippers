using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class MissingEnvelopeRuleTests
{
    [Theory]
    [InlineData("public interface IPayment { bool IsSettled(); }", "IPayment", "public bool IsSettled() => true;")]
    [InlineData("public interface IPayment { bool Settled { get; } }", "IPayment", "public bool Settled => true;")]
    [InlineData("public interface IPayment<T> { T Receipt(); }", "IPayment<int>", "public int Receipt() => 1;")]
    [InlineData("public interface IPayment : System.IDisposable { bool IsSettled(); }", "IPayment", "public bool IsSettled() => true; public void Dispose() { }")]
    [InlineData("namespace Shop { public interface IPayment { bool IsSettled(); } }", "Shop.IPayment", "public bool IsSettled() => true;")]
    public void Rule_ReportsTheInterfaceOnce(string contract, string implemented, string member) =>
        Assert.Equal(
            ["SNIP1038_MissingEnvelope"],
            new ReportedIds(
                new MissingEnvelopeRule(),
                $$"""
                {{contract}}
                public sealed class CardPayment : {{implemented}} { {{member}} }
                public sealed class InvoicePayment : {{implemented}} { {{member}} }
                public static class Gifts { private sealed class GiftPayment : {{implemented}} { {{member}} } }
                """
            )
        );

    [Fact]
    public void Rule_NamesTheEnvelopeAndTwoClasses() =>
        Assert.Equal(
            "3 classes implement 'IPayment' by themselves, such as 'CardPayment' and 'InvoicePayment'. Write an abstract class 'PaymentEnvelope' that takes a lambda for each member, and derive them from it.",
            Assert.Single(
                new ReportedDiagnostics(
                    new MissingEnvelopeRule(),
                    """
                    public interface IPayment { bool IsSettled(); }
                    public sealed class CardPayment : IPayment { public bool IsSettled() => true; }
                    public sealed class InvoicePayment : IPayment { public bool IsSettled() => false; }
                    public sealed class GiftPayment : IPayment { public bool IsSettled() => true; }
                    """
                )
            ).GetMessage()
        );

    [Theory]
    [InlineData("public interface IPayment { bool IsSettled(); } namespace Ram { public sealed class RamPayment : IPayment { public bool IsSettled() => true; } } namespace File { public sealed class RamPayment : IPayment { public bool IsSettled() => true; } }")]
    [InlineData("public interface IPayment { bool IsSettled(); } public static class Cards { public sealed class Payment : IPayment { public bool IsSettled() => true; } } public static class Gifts { public sealed class Payment : IPayment { public bool IsSettled() => true; } }")]
    [InlineData("public interface IPayment { bool IsSettled(); } public static class Payments { private abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); } } public sealed class CardPayment : IPayment { public bool IsSettled() => true; } public sealed class GiftPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { bool IsSettled(); bool IsOpen() => !IsSettled(); const int LIMIT = 3; } public sealed class CardPayment : IPayment { public bool IsSettled() => true; } public sealed class GiftPayment : IPayment { public bool IsSettled() => true; }")]
    public void Rule_ReportsWhatOnlyLooksLikeAnException(string snippet) =>
        Assert.Equal(
            ["SNIP1038_MissingEnvelope"],
            new ReportedIds(
                new MissingEnvelopeRule(),
                snippet
            )
        );

    [Theory]
    [InlineData("public interface IPayment { bool IsSettled(); } public sealed class CardPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { const int LIMIT = 3; } public sealed class CardPayment : IPayment { } public sealed class GiftPayment : IPayment { }")]
    [InlineData("public interface IPayment { public enum Kind { Card } } public sealed class CardPayment : IPayment { } public sealed class GiftPayment : IPayment { }")]
    [InlineData("public interface IPayment { bool IsSettled() => true; } public sealed class CardPayment : IPayment { } public sealed class GiftPayment : IPayment { }")]
    [InlineData("public interface IPayment { static bool IsSettled() => true; } public sealed class CardPayment : IPayment { } public sealed class GiftPayment : IPayment { }")]
    [InlineData("public interface Item { bool IsSettled(); } public sealed class CardItem : Item { public bool IsSettled() => true; } public sealed class GiftItem : Item { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { bool IsSettled(); } public sealed class CardPayment : IPayment { public bool IsSettled() => true; } public sealed class CardPayment<T> : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { bool IsSettled(); } public abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); } public sealed class CardPayment : IPayment { public bool IsSettled() => true; } public sealed class GiftPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { T Receipt<T>(); } public sealed class CardPayment : IPayment { public T Receipt<T>() => default!; } public sealed class GiftPayment : IPayment { public T Receipt<T>() => default!; }")]
    [InlineData("public interface IArchive { T Receipt<T>(); } public interface IPayment : IArchive { bool IsSettled(); } public sealed class CardPayment : IPayment { public bool IsSettled() => true; public T Receipt<T>() => default!; } public sealed class GiftPayment : IPayment { public bool IsSettled() => true; public T Receipt<T>() => default!; }")]
    [InlineData("public interface IPayment { static abstract bool IsSettled(); } public sealed class CardPayment : IPayment { public static bool IsSettled() => true; } public sealed class GiftPayment : IPayment { public static bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { bool IsSettled(out string text); } public sealed class CardPayment : IPayment { public bool IsSettled(out string text) { text = \"\"; return true; } } public sealed class GiftPayment : IPayment { public bool IsSettled(out string text) { text = \"\"; return true; } }")]
    [InlineData("public interface IPayment { bool IsSettled(System.ReadOnlySpan<char> text); } public sealed class CardPayment : IPayment { public bool IsSettled(System.ReadOnlySpan<char> text) => true; } public sealed class GiftPayment : IPayment { public bool IsSettled(System.ReadOnlySpan<char> text) => true; }")]
    [InlineData("public interface IPayment { } public sealed class CardPayment : IPayment { } public sealed class GiftPayment : IPayment { }")]
    [InlineData("public interface IReceipt { string Text(); } public interface IPayment : IReceipt { } public sealed class CardPayment : IPayment { public string Text() => \"\"; } public sealed class GiftPayment : IPayment { public string Text() => \"\"; }")]
    [InlineData("public interface IPayment { bool Settled { get; } } public sealed record CardPayment(bool Settled) : IPayment; public sealed record GiftPayment(bool Settled) : IPayment;")]
    [InlineData("public interface IPayment { bool IsSettled(); } public struct CardPayment : IPayment { public bool IsSettled() => true; } public struct GiftPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface IPayment { bool IsSettled(); } public sealed class CardPayment : System.Exception, IPayment { public bool IsSettled() => true; } public sealed class GiftPayment : System.Exception, IPayment { public bool IsSettled() => true; }")]
    [InlineData("public interface Payment { bool IsSettled(); } public sealed class CardPayment : Payment { public bool IsSettled() => true; } public sealed class GiftPayment : Payment { public bool IsSettled() => true; }")]
    [InlineData("public sealed class CardPayment : System.IDisposable { public void Dispose() { } } public sealed class GiftPayment : System.IDisposable { public void Dispose() { } }")]
    public void Rule_PassesWhatNeedsNoEnvelope(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new MissingEnvelopeRule(),
                snippet
            )
        );

    [Fact]
    public void Rule_ReportsTheInterfaceItself() =>
        Assert.Equal(
            0,
            Assert.Single(
                new ReportedDiagnostics(
                    new MissingEnvelopeRule(),
                    """
                    public interface IPayment { bool IsSettled(); }
                    public sealed class CardPayment : IPayment { public bool IsSettled() => true; }
                    public sealed class GiftPayment : IPayment { public bool IsSettled() => true; }
                    """
                )
            ).Location
                .GetLineSpan()
                .StartLinePosition
                .Line
        );
}
