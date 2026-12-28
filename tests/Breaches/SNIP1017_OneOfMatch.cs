namespace Breaches.SNIP1017_OneOfMatch;

public sealed class Order
{
    public int Total(OneOf.OneOf<int, string> invoice) => invoice.AsT0;
}
