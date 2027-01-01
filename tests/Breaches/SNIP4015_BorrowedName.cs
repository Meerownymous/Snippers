namespace Breaches.SNIP4015_BorrowedName;

public interface IPayment { bool IsSettled(); }

public sealed class Payment
{
    public string Text() => "paid";
}
