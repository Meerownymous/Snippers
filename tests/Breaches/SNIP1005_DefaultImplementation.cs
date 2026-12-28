namespace Breaches.SNIP1005_DefaultImplementation;

public interface IInvoice
{
    decimal Net();

    decimal Gross() => Net() * 1.19m;
}
