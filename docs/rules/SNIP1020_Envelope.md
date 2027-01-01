# SNIP1020_Envelope: A class wears the envelope of its interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An envelope is an abstract class that implements an interface by passing each call on. We want all the forwarding to be
in the envelope. The class that derives from it then only says what is special about it.

```csharp
// The envelope of IPayment
public abstract class PaymentEnvelope(Func<bool> settled) : IPayment
{
    public bool IsSettled() => settled();
}

// Breaks the rule
public sealed class CardPayment(ICard card) : IPayment
{
    public bool IsSettled() => card.IsCharged();
}

// Follows it
public sealed class CardPayment(ICard card)
    : PaymentEnvelope(card.IsCharged);
```

## When the rule asks for an envelope

The rule applies as soon as your code has an envelope for the interface. It recognizes one by three signs:

- The class is abstract.
- It implements the interface.
- It is named after the interface: `PaymentEnvelope` for `IPayment`.

### Envelopes of other projects

An envelope in a project that you reference counts too. One from a package doesn't.

### Records and structs

A record and a struct can't derive from an envelope, so the rule asks you to make them a class.

### A class with another base class

A class can't have a second base class. So the rule accepts a class that already derives from another one, such as a
`NoStockException : Exception, IRefusal`.

## An interface with a generic member

A lambda can't implement a generic member such as `T Archive<T>()`. If an interface has one, its classes implement it
themselves and pass. This changes if a class next to the envelope implements the interface and only takes lambdas, such
as a `LambdaArchives(Func<object>)`. Every other class can then derive from the envelope and pass it that object.
