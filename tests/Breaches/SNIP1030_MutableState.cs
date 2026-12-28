namespace Breaches.SNIP1030_MutableState;

public interface INumbers { int Next(); }

public sealed class InvoiceNumbers : INumbers
{
    private int last;

    public int Next() => last++;
}
