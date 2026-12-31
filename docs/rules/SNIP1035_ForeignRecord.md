# SNIP1035_ForeignRecord: A use case declares its own input and outcome

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If you open a use case, you want to see what goes in and what comes out. A record that several use cases share has to
carry what all of their callers need together. Each caller then gets more than it asked for, and a change for one
changes the others too.

```csharp
// Breaks the rule: both records are declared elsewhere
public sealed class Ordering : IUseCase<OrderRequest, Order> { }

// Follows it
public sealed class Ordering
    : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, SoldOut>>
{
    public sealed record Wish(string Title);
    public sealed record Placed(Guid Id);
}
```

## Say which interface is a use case

The rule reports nothing until you set both keys in the `.editorconfig`:

```ini
[*.cs]
snippers.boundary_interfaces = IUseCase
snippers.input_name = Wish
```

| Key | What it lists |
| --- | --- |
| `snippers.boundary_interfaces` | generic interfaces, without namespace. The last argument is the outcome, the others are the input |
| `snippers.input_name` | the name of every nested input |

[SNIP1036_ScatteredPart](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1036_ScatteredPart.md)
and [SNIP1037_SurplusNesting](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1037_SurplusNesting.md)
read the same keys. Together, they leave at most two nested records at a use case.

In a `OneOf`, only the first case is the outcome. The other cases are refusals, and each has a file of its own.

## What passes

- Plain values, enums, and everything from the SDK, from a package or from another project
- A record without values, such as `Deleted`
- An array, a collection or a generic container of your own, if the record in it is nested
- A generic decorator, such as `Retrying<TWish, TOutcome>`
- A decorator for one use case, if it has the same input and the same outcome
- A test project, which has the property `IsTestProject`

## What the rule can't see

- A class or an interface that isn't a record
- A use case that a lambda makes, without a class of its own
- Whether the name of the outcome tells anything. `Placed` does, `Result` doesn't.
