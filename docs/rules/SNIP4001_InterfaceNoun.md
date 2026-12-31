# SNIP4001_InterfaceNoun: A class carries a word of its own and the noun of its interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know two things from the name of a class: what it can do, and what makes it special. The noun of its
interface says what it can do, because whoever knows `IOrders` knows its methods. A word in front says what is special.

```csharp
public interface IOrders { Order Order(Guid id); }

// Breaks the rule: the name hides that these are orders
public sealed class Shelf : IOrders { }

// Breaks it too: the name says nothing special
public sealed class Orders : IOrders { }

// Follows it
public sealed class FileOrders : IOrders { }
```

The noun is the last word of the interface's name. The class spells it the same way: `Orders` for an `IOrders`, and
`Order` for an `IOrder`.

## What passes

- An interface from the namespaces `System` and `Xunit`, because a class that implements one is named after its content.
- An interface that ends in -able, such as `IPayable`, because it names a trait.
- An interface that ends in `Handler`, `Producer`, `Factory`, `Manager`, `Service` or `Helper`, because these words
  don't say what a class is.
- An interface that only comes from a base class of a package, as with `Counter : ComponentBase`.

### An envelope of a package

A package may contain a base class whose name ends in `Envelope`. If you derive from a `FactEnvelope`, you chose its
interface, so the rule asks for the noun there.

## Your own exceptions

The classes of some interfaces have better names without the noun. A rule of a shop is called `IsOverdue`, because that
is the fact it states. List such interfaces in the `.editorconfig`, separated by commas:

```ini
[*.cs]
snippers.interfaces_without_noun = IRule, IDeed
```
