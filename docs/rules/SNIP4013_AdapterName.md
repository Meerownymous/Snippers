# SNIP4013_AdapterName: A class named AsX is an IX

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want `As` to have one meaning: the class wraps what it is given and answers as the interface behind the name does.
Whoever reads `AsPosts` then knows that it is an `IPosts`.

```csharp
// Breaks the rule
public sealed class AsReport(IPosts posts) : IPosts { }

// Follows it
public sealed class AsPosts(Post[] posts) : IPosts { }
```

The interface may come through a base class, such as an envelope.

## Find the name

Say what the class does, then the noun of the interface it has. The word behind `As` is often a role that the class
plays in the code around it, and it stays out.

| The class | Broken | Follows |
| --- | --- | --- |
| an `IPrice` that asks a condition | `AsDiscount` | `ConditionalPrice` |
| an `IPosts` that leaves some out | `AsSelection` | `FilteredPosts` |
| an `IPrice` that only answers what it is given | `AsAmount` | `GivenPrice` |

`Given` fits the last row alone. A class that asks, picks or changes says so.

## What passes

- A record and a static class
- A word that begins with the same letters, such as `Assembly`
- An extension method, for [SNIP1025_InstantiatingSmart](SNIP1025_InstantiatingSmart.md) holds its name to its class
