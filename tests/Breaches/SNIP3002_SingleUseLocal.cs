namespace Breaches.SNIP3002_SingleUseLocal;

public sealed class Invoice(decimal net)
{
    public decimal Total()
    {
        var tax = net * 0.2m;
        return net + tax;
    }
}
