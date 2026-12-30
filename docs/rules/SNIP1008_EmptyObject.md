# SNIP1008_EmptyObject: An object carries data or behaviour

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

An empty class only says something with its name. If a caller gets a `Paid`, it still has to ask which invoice was paid.
We want the answer to include that.

```csharp
// Breaks the rule
public sealed record Paid;

// Follows it
public sealed record Paid(Guid InvoiceId);
```

The rule reports a class, a struct or a record without a field, a property, an event or a method. If it only has a
constructor, it counts as empty.

## snippers.empty_types lists what may be empty

Sometimes code needs an empty class, such as for a query that takes a filter but has nothing to filter by. List the
names of such classes in the `.editorconfig`, separated by commas:

```ini
[*.cs]
snippers.empty_types = Filter, Nothing
```

Write each name without its namespace. The list is empty by default.

## What passes

- A class with a base class, such as an exception, because it inherits the content of the base class
- A class whose interface comes from a package, such as `ICollectionFixture<T>` of xunit
- A `partial` class that a source generator fills
- A class that only nests xunit test classes
