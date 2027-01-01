namespace Breaches.SNIP1038_MissingEnvelope;

public interface IPayment { bool IsSettled(); }

public sealed class CardPayment : IPayment
{
    public bool IsSettled() => true;
}

public sealed class InvoicePayment : IPayment
{
    public bool IsSettled() => false;
}
