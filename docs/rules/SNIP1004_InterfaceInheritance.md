# SNIP1004_InterfaceInheritance: An interface inherits no interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to understand an interface from one file. If it inherits another one, we have to open that file too, and then
the next one above it. Each class also has to implement what all of them declare.

```csharp
// Breaks the rule
public interface IArchive : IPosts
{
    Post[] Archived();
}

// Follows it: the interface declares what its callers need
public interface IArchive
{
    Post[] Archived();
}
```

A caller that needs the posts and the archive takes both, each by its own interface. If an interface inherits several
others, the rule reports it once for each one it names after the colon.

## What passes

The contracts of .NET that [SNIP1002_InterfaceCount](SNIP1002_InterfaceCount.md) lists, such as `IDisposable`. They are
plumbing of the language, and a `using` only works with an interface that inherits it.
