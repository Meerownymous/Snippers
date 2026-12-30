# SNIP1011_RecordValues: A record holds values

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Two records are equal if their values are equal. An object behind an interface breaks this, because it is only equal to
itself. You also can't save it to a file as a value.

```csharp
// Breaks the rule
public sealed record Draft(string Title, IAuthor Author);

// Follows it: the record keeps the name of the author
public sealed record Draft(string Title, string AuthorName);
```

If a record needs the object itself, make it a class. The rule also finds the interface inside an array, a collection or
a tuple: `IReadOnlyList<IAuthor>`.

## What passes

- The interfaces of .NET and of packages, such as `IReadOnlyList<Guid>`
- A class that has an interface among its values
- A static member of a record

The interfaces of every project that you reference count as your own code.
