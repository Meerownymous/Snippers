namespace Breaches.SNIP1020_Envelope;

public interface IPayment { bool IsSettled(); }

public abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment
{
    public bool IsSettled() => settled();
}

public sealed class CardPayment : IPayment
{
    public bool IsSettled() => true;
}
