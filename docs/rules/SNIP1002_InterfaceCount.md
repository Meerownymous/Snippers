# SNIP1002_InterfaceCount: A class implements one interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know the role of a class from one name. A class with two interfaces has two roles, and a reader has to find
out which one a caller means. The rule also counts the interfaces of a struct, of a record, and of each base class in
the same project.

```csharp
// Breaks the rule
public sealed class Report : IOrders, IPrintable { }

// Follows it: the second class prints what the first one holds
public sealed class FileOrders : IOrders { }
public sealed class PrintedOrders(IOrders orders) : IPrintable { }
```

## Contracts of .NET don't count

They are plumbing of the language and say nothing about a role:

- `IDisposable` and `IAsyncDisposable`
- `IEquatable<T>` and `IComparable<T>`
- `IEnumerable`, if the class also has `IEnumerable<T>` or an interface that includes it, such as `IReadOnlyList<T>`

## Two interfaces for a third-party API

Some libraries need one object that implements two of their interfaces, and offer no other way. Such a class only
connects your code to that library and does nothing else. Mark it with a pragma and a comment that names the API, and
add its file to [the list of exceptions](SNIP1027_UnapprovedException.md):

```csharp
// Marten asks the operation itself to translate its failure,
// and offers no other way.
#pragma warning disable SNIP1002_InterfaceCount
public sealed class DeadlockOperation
    : IStorageOperation, IExceptionTransform
```
