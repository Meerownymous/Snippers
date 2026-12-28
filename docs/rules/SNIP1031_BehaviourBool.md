# SNIP1031_BehaviourBool: A bool that picks behaviour is two classes

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to know from its name what an object does. A `bool` in the constructor hides two classes in one, and the call
`new Export(posts, true)` tells nobody which one it builds.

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

The rule reports a condition that is nothing but a `bool` parameter of the constructor or a `readonly` `bool`
field, negated or not. It reads an `if` and a `?:` alike.

## What passes

- A `bool` that a method takes or answers: `scope.CanRead(post)`
- A field that changes, for [SNIP1030_MutableState](SNIP1030_MutableState.md) reports it
- A `bool` that the object only hands on
- A condition with more in it: `isOpen && total > 100`
- A record, for its values are data
