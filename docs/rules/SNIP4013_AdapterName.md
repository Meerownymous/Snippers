# SNIP4013_AdapterName: A class named AsX is an IX

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want `As` to have one meaning: the class wraps what it gets and turns it into the interface after `As`. If you read
`AsPosts`, you know that it is an `IPosts`.

```csharp
// Breaks the rule
public sealed class AsReport(IPosts posts) : IPosts { }

// Follows it
public sealed class AsPosts(Post[] posts) : IPosts { }
```

The interface may come from a base class, such as an envelope.

## Find the name

Say what the class does, and then add the noun of its interface. The word after `As` often describes a role that the
class has in the code around it. Leave that role out.

| The class | Breaks the rule | Follows it |
| --- | --- | --- |
| an `IPrice` that asks a condition | `AsDiscount` | `ConditionalPrice` |
| an `IPosts` that leaves some out | `AsSelection` | `FilteredPosts` |
| an `IPrice` that only returns what it is given | `AsAmount` | `GivenPrice` |

`Given` only fits the last row. If a class asks, picks or changes something, its name says so.

## What passes

- A record and a static class
- A word that begins with the same letters, such as `Assembly`
- An extension method, because [SNIP1025_InstantiatingSmart](SNIP1025_InstantiatingSmart.md) compares its name with its
  class
