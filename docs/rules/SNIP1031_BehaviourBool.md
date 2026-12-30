# SNIP1031_BehaviourBool: A bool that picks behaviour is two classes

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to know from its name what an object does. A `bool` in the constructor hides two classes in one, and nobody can
tell from `new Export(posts, true)` which one it builds.

```csharp
// Breaks the rule
public sealed class Export(IPosts posts, bool zipped) : IExport
{
    public byte[] Bytes() => zipped ? posts.Zipped() : posts.Plain();
}

// Follows it
public sealed class ZipExport(IPosts posts) : IExport
{
    public byte[] Bytes() => posts.Zipped();
}
```

The rule reports a condition that is only a `bool` parameter of the constructor or a `readonly` `bool` field, negated or
not. It checks both an `if` and a `?:`.

## What passes

- A `bool` that a method takes or returns: `scope.CanRead(post)`
- A field that changes, because [SNIP1030_MutableState](SNIP1030_MutableState.md) reports it
- A `bool` that the object only passes on
- A condition with more in it: `isOpen && total > 100`
- A record, because its values are data
