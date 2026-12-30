# SNIP4010_EnvelopeName: An envelope is named for the interface it implements

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An envelope passes on the calls of one interface. Its name should say which one, so whoever knows `IOrders` knows what
they get from an `OrdersEnvelope`.

```csharp
public interface IOrders { int Count(); }

// Breaks the rule: there is no IOrderRows, and the class does work
public abstract class OrderRowsEnvelope : List<string>
{
    public OrderRowsEnvelope(IOrders orders) =>
        Add($"{orders.Count()} orders");
}

// Follows it: the envelope of IOrders
public abstract class OrdersEnvelope(IOrders inner) : IOrders
{
    public int Count() => inner.Count();
}
```

## Shared work belongs in a class

If a base class shares work between its subclasses, that work is hidden in the inheritance. We put the work into a
class, and the subclasses pass it to an envelope. An interface of .NET can have an envelope too: `EnumerableEnvelope<T>`
for an `IEnumerable<T>`.

```csharp
using System.Collections;
using System.Collections.Generic;

// Follows it: the envelope of IEnumerable<T>
public abstract class EnumerableEnvelope<T>(IEnumerable<T> inner)
    : IEnumerable<T>
{
    public IEnumerator<T> GetEnumerator() => inner.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

## What the rule checks

The rule checks each abstract class whose name ends in `Envelope`. The class has to declare the interface itself. It
must not have a base class, because a base class would bring its own work. The rule also reports an envelope that
inherits from another one.

## What passes

- A record such as `PaperEnvelope`, because it contains data
- A class that isn't abstract, because nobody has to derive from it

## A base class of a framework

Some frameworks offer a base class and no interface, as .NET does with `Stream`. If your class derives from it and
passes calls on, it isn't one of our envelopes. Give it another name, such as `ForwardingStream`.
