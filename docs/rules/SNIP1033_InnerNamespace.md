# SNIP1033_InnerNamespace: Only its own project names what is in an inner namespace

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Your stored records are public, so every project could use them. If the web project does, the storage shapes the API,
and data goes out that no client asked for. An inner namespace belongs to its own project, and the others only take what
a use case hands them.

```csharp
// Breaks the rule, in the project Shop.Web
public string Title(Shop.Entities.Order order) => order.Title;

// Follows it: OrderLine is the outcome of a use case
public string Title(OrderLine line) => line.Title;
```

[SNIP1032_StoredRecord](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1032_StoredRecord.md)
gives the reasons in full and keeps these records out of the use cases.

## List your inner namespaces

Write the full names in the `.editorconfig`, separated by commas. The namespaces below them are included:

```ini
[*.cs]
snippers.inner_namespaces = Shop.Entities
```

The list is empty by default. If several projects share the entities, set the key only for the folders that may not see
them. Then also set `snippers.stored_namespaces` for all files, because `SNIP1032_StoredRecord` would otherwise not know
in the other folders what is stored.

## What the rule reports

- Every place that names a class, a record, a struct or an interface from there, also as a generic argument
- A `var` and a `new(…)` that stand for one

## What passes

- An enum, because an outcome may contain it
- A test project, because a test plants its own entities. `Microsoft.NET.Test.Sdk` sets the property `IsTestProject`
  that tells the rule. For a project that only helps tests, set `<IsTestProject>true</IsTestProject>` yourself.
- A `using` of the namespace and a name in a doc comment

## What the rule can't see

- A lambda parameter without its type: `orders.Select(order => order.Title)`
- A member of a value that no local holds: `useCase.Newest().Title`
- Code that Razor generates from a `.razor` or a `.cshtml` file
- Reflection

A stored record has to come from somewhere first. If no use case hands one out, these ways are closed as well.
