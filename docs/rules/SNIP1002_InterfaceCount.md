# SNIP1002_InterfaceCount: A class implements one interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know the role of a class from one name. A class with two interfaces has two roles, and a reader has to find
out which one a caller means. The rule counts the interfaces of a struct, a record and each base class in the same project too.

```csharp
// Breaks the rule
public sealed class Report : IOrders, IPrintable { }

// Follows it: the second class prints what the first one holds
public sealed class FileOrders : IOrders { }
public sealed class PrintedOrders(IOrders orders) : IPrintable { }
```

## Contracts of .NET count for nothing

They are plumbing of the language and say nothing about a role:

- `IDisposable` and `IAsyncDisposable`
- `IEquatable<T>` and `IComparable<T>`
- `IEnumerable` beside `IEnumerable<T>` or an interface that brings it, such as `IReadOnlyList<T>`

## Two interfaces at the border of a third-party API

Some libraries ask one object for two of their interfaces, and offer no other way. The class stays at that border and
does nothing else. A pragma marks it, a comment names the API, and
[the list of exceptions](SNIP1027_UnapprovedException.md) names the file:

```csharp
// Marten asks the operation itself to translate its failure,
// and offers no other way.
#pragma warning disable SNIP1002_InterfaceCount
public sealed class DeadlockOperation
    : IStorageOperation, IExceptionTransform
```
