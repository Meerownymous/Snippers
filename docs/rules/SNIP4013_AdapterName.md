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

## What passes

- A record and a static class
- A word that begins with the same letters, such as `Assembly`
- An extension method, for [SNIP1025_InstantiatingSmart](SNIP1025_InstantiatingSmart.md) holds its name to its class
