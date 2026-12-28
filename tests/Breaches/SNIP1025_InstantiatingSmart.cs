namespace Breaches.SNIP1025_InstantiatingSmart;

public static class PriceSmarts
{
    public static decimal Gross(this decimal net) => net * 1.19m;
}
