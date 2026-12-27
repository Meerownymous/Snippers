namespace Breaches.STRICT1025;

public static class PriceSmarts
{
    public static decimal Gross(this decimal net) => net * 1.19m;
}
