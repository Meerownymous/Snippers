# SNIP1032_StoredRecord: A stored record stays behind its boundary

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A use case packs its data anew before it hands them out, for two reasons:

| Reason | What happens if a stored record goes out |
| --- | --- |
| Independence | The storage shapes the API. A new column changes every client, and a wish of a client changes the storage. |
| Data minimisation | The caller gets everything, and also every value that somebody adds later. A record for the caller makes you decide about each value. |

```csharp
public sealed record Order(Guid Id, string Title, string CardNumber);

// Breaks the rule: the caller sees the card number
public sealed class AllOrders : IUseCase<Period, Order[]> { }

// Follows it
public sealed record OrderLine(string Title);
public sealed class AllOrders : IUseCase<Period, OrderLine[]> { }
```

## Your project says what is stored

The rule reports nothing until you name your boundary and your storage in the `.editorconfig`:

```ini
[*.cs]
snippers.boundary_interfaces = IUseCase
snippers.storing_types = EntityBlueprint
snippers.inner_namespaces = Shop.Entities
```

| Key | What it lists |
| --- | --- |
| `snippers.boundary_interfaces` | generic interfaces, without namespace. No stored record may be in their arguments |
| `snippers.storing_types` | generic classes, without namespace. If the code names an `EntityBlueprint<Order>`, `Order` is stored |
| `snippers.inner_namespaces` | full namespaces. Everything in them and below them is stored |

You need the first key and one of the other two. A record or a class that a stored record contains is stored as well,
at any depth. The message names the way there:

```text
'AllOrders' lets a stored record cross IUseCase:
Page.Lines.Address: Address is stored as Order.Customer.Address.
```

## Where the rule looks

- In what goes in and in what comes out: every argument of the interface counts.
- Inside arrays, unions, tuples and every other generic argument, such as `OneOf<Order[], Refusal>` or `Func<Order>`
- Inside the public properties, fields and results of your own records and classes, also computed and inherited ones
- At a record that inherits from a stored one
- At a generic class where you create it: `new Mapped<Period, Order>(…)`. If it only passes on what an inner use case
  has, the rule reports the inner one.

## What passes

- An enum, because it has no values that could leak
- A class of a package or of the SDK, such as `Guid`
- A generic decorator, such as `Retrying<TWish, TOutcome>`
- What a class keeps private
- A value that a stored record computes, because it isn't stored

## What the rule can't see

The rule only reports what is certain. Look for the rest in a review:

| What | Why the rule passes it |
| --- | --- |
| an outcome with more than the caller needs | No rule knows what a client does with a value. Ask who reads it. |
| a stored record, copied under another name | A page may really show every value, so a full copy can be right. |
| one outcome for several use cases | It has everything that any of them needs. For a small one, such as `MuteState(bool IsMuted)`, that is right. |
| an `object`, a `dynamic` or an interface that a stored record implements | It may stand for something else. |
| an extension method that turns an outcome into a stored record | It isn't part of the outcome. |
| a method of a package that creates a use case | The code never names its class. |
| an `EntityBlueprint<Order>` in a project that you reference | The compiler doesn't show it. List the namespace of the entities instead. |
| a property without a setter, in a stored record of a referenced project | It looks like a computed one. |
