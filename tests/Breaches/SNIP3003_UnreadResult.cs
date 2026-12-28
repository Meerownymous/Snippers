namespace Breaches.SNIP3003_UnreadResult;

public interface IInvoices { void Pay(int number); }

public sealed class PaidInvoices(System.Collections.Generic.List<int> paid) : IInvoices
{
    public void Pay(int number)
    {
        Added(number);
    }

    private int Added(int number)
    {
        paid.Add(number);
        return paid.Count;
    }
}
