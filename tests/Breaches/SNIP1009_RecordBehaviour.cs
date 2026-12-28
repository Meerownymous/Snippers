namespace Breaches.SNIP1009_RecordBehaviour;

public sealed record Invoice(decimal Net)
{
    public decimal Gross() => Net * 1.19m;
}
