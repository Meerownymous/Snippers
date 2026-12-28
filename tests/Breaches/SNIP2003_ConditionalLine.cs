namespace Breaches.SNIP2003_ConditionalLine;

public sealed class Discount(decimal total)
{
    public decimal Rate() =>
        total > 100 ? 0.1m
            : 0m;
}
