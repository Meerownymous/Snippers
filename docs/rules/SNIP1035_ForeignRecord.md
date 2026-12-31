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

The rule reports nothing until you set the first two keys in the `.editorconfig`:

```ini
[*.cs]
snippers.boundary_interfaces = IUseCase
snippers.input_name = Wish
snippers.union_types = Result
```

| Key | What it lists |
| --- | --- |
| `snippers.boundary_interfaces` | generic interfaces, without namespace. The last argument is the outcome, and the one before it is the input |
| `snippers.input_name` | the name of every nested input, only one |
| `snippers.union_types` | your own unions, without namespace, if you don't use `OneOf` |

[SNIP1036_ScatteredPart](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1036_ScatteredPart.md)
and [SNIP1037_SurplusNesting](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1037_SurplusNesting.md)
read the same keys. Together, they leave at most two nested records at a use case.

| Case of a union | What it is |
| --- | --- |
| the first, as in `OneOf<Placed, SoldOut>` | the outcome |
| every other one, also `Refused<SensorFault>` | a refusal, with a file of its own. The three rules don't look into it |

## What passes

- Plain values, enums, and everything from the SDK, from a package or from another project
- A record without values, such as `Deleted`, if no subclass has any
- An array, a collection or a generic container of your own, if the record in it is nested
- A generic decorator, such as `Retrying<TWish, TOutcome>`
- A decorator, if its constructor takes a use case with the same input and the same outcome
- A test project, which has the property `IsTestProject`

## What the rule can't see

- A class or an interface that isn't a record
- An argument before the input, such as the user in `IActing<TUser, TWish, TOutcome>`
- A use case that a lambda makes, without a class of its own
- Whether the name of the outcome tells anything. `Placed` does, `Result` doesn't.
