namespace Breaches.SNIP4011_CommentPlace;

public interface IInvoices { int Total(int number); }

public sealed class PaidInvoices : IInvoices
{
    public int Total(int number) => Doubled(number);

    /// <summary>The number, twice.</summary>
    private static int Doubled(int number) => number * 2;
}
