namespace Breaches.SNIP1012_StaticField;

public interface INumbers { int Next(); }

public sealed class InvoiceNumbers : INumbers
{
    private static int last;

    public int Next() => last++;
}
