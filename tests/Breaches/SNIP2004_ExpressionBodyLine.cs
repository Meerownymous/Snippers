namespace Breaches.SNIP2004_ExpressionBodyLine;

public sealed class Discount(decimal total)
{
    public decimal Rate()
        => total / 100;
}
