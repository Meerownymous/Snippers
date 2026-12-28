namespace Breaches.SNIP3004_SingleAwait;

public interface IInvoices { System.Threading.Tasks.Task<int> Total(int number); }

public sealed class PaidInvoices(IInvoices inner) : IInvoices
{
    public async System.Threading.Tasks.Task<int> Total(int number) => await inner.Total(await inner.Total(number));
}
