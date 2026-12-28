namespace Breaches.STRICT1030;

public interface INumbers { int Next(); }

public sealed class InvoiceNumbers : INumbers
{
    private int last;

    public int Next() => last++;
}
