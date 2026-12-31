# SNIP1038_MissingEnvelope: An interface with several classes has an envelope

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If several classes implement an interface, each one repeats its members. We want these members once, in an envelope: an
abstract class that takes a lambda for each member. A class that derives from it only says what is special about it.

```csharp
// Breaks the rule: two classes repeat IsSettled
public interface IPayment
{
    bool IsSettled();
}

public sealed class CardPayment(ICard card) : IPayment
{
    public bool IsSettled() => card.IsCharged();
}

public sealed class InvoicePayment(IInvoice invoice) : IPayment
{
    public bool IsSettled() => invoice.IsPaid();
}
```

```csharp
// Follows it
public interface IPayment
{
    bool IsSettled();
}

public abstract class PaymentEnvelope(Func<bool> settled) : IPayment
{
    public bool IsSettled() => settled();
}

public sealed class CardPayment(ICard card)
    : PaymentEnvelope(card.IsCharged);

public sealed class InvoicePayment(IInvoice invoice)
    : PaymentEnvelope(invoice.IsPaid);
```

The rule reports the interface once. After you write the envelope,
[SNIP1020_Envelope](SNIP1020_Envelope.md) finds every class that doesn't derive from it yet.

## Which classes count

The rule counts the classes in the project of the interface, and reports from two on. A class and its generic twin, such
as `CardPayment` and `CardPayment<T>`, count as one. These don't count:

| What | Why |
| --- | --- |
| a record or a struct | it can't derive from an envelope |
| a class with another base class | it can't have a second one |
| a generated class | you can't change it |

### What the rule doesn't find

The rule only counts the classes in the project of the interface. If an interface has all its classes in other projects,
such as three test doubles in a test project, nothing reports it. Write the envelope yourself in that case.

## What passes

| The interface | Why |
| --- | --- |
| has only one class | nothing repeats |
| has a generic member, a static abstract one, or a `ref`, `out` or `Span<T>` parameter | no `Func` or `Action` fits |
| has no member that a class must implement, such as one with only constants or default implementations | an envelope has nothing to pass on |
| comes from a package | you can't add a class next to it |
| has a name without an `I` and a capital in front, such as `Item` | an envelope is recognized by the name of its interface |
