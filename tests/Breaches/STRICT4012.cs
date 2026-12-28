namespace Breaches.STRICT4012;

public interface IInvoices { int Total(int number); }

public sealed class PaidInvoices : IInvoices
{
    public int Total(int number)
    {
        // Twice the number.
        return number * 2;
    }
}
