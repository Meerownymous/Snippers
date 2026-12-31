# SNIP1015_MemberDocumentation: An interface member and an extension method carry a doc comment

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a caller to know what a member returns without reading the classes behind it. The comment is on the interface,
so you write it once for all its classes. An extension method has no interface, so its comment is on the method itself.

```csharp
// Breaks the rule
public interface IPosts
{
    Post Post(Guid id);
}

// Follows it
public interface IPosts
{
    /// <summary>The post, or a KeyNotFoundException.</summary>
    Post Post(Guid id);
}
```

The rule asks for a comment on public methods, properties, indexers and events. The rule also works in a project without
a documentation file.

## What passes

- A class member that implements an interface member doesn't need its own comment.
- An override and every other method of a class pass.
- A partial method needs one comment, at its declaration or at its body.
