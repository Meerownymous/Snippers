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
snippers.stored_types = Stale
snippers.inner_namespaces = Shop.Entities
```

| Key | What it lists |
| --- | --- |
| `snippers.boundary_interfaces` | generic interfaces, without namespace. No stored record may be in their arguments |
| `snippers.storing_types` | generic classes, without namespace. If the code names an `EntityBlueprint<Order>`, `Order` is stored |
| `snippers.stored_types` | names that are stored themselves, from your code or a package. If two have the same name, `Stale` means both, and the full name `Storage.Commits.Stale` only one |
| `snippers.inner_namespaces` | full namespaces. Everything in them and below them is stored, and other projects can't name it |
| `snippers.stored_namespaces` | the same, but other projects may name it. A namespace of a package works too, such as `Storage.Commits`. Choose a narrow one, because a very large one costs seconds in each build |

You need the first key and one of the others. The rule looks for them in the whole project, so it doesn't matter which
file they belong to. A record or a class that a stored record contains is stored as well, at any depth. The message
names the way there:

```text
'AllOrders' lets a stored record cross IUseCase:
Page.Lines.Address: Address is stored as Order.Customer.Address.
```

## Where the rule looks

| Place | Example |
| --- | --- |
| every argument of the interface, so what goes in and what comes out | `IUseCase<Order, Order>` |
| arrays, unions, tuples and every other generic argument | `OneOf<Order[], Refusal>`, `Func<Order>` |
| public members of your own records and classes, also computed and inherited ones | `Page.Order` |
| callbacks and conversions | `Match(Func<Order, T> found)` |
| subclasses of an outcome, and records that implement it in its own namespace | `Found(Order Order) : Answer` |
| a record that inherits from a stored one | `FullOrder : Order` |
| a call or a `new` that gives a use case | `views.Mapped(id => new Order(id))` |

If a use case only passes on what an inner one has, the rule reports the inner one.

An id type of your own, such as `OrderId`, is stored too. Hand out its `Guid` instead.

## What passes

- An enum, because it has no values that could leak
- A class of a package or of the SDK, such as `Guid`, unless you list it or its namespace
- A generic decorator, such as `Retrying<TWish, TOutcome>`
- A generic container of your own, such as a `Page<Line>` in a stored record. `Line` is stored, and `Page<View>` passes.
  The other values of the container pass too, such as a `Cursor`, unless you list the container itself as stored.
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
| an interface that a class implements, or a record in another namespace | It may be a trait that has nothing to do with this outcome. |
| an extension method that turns an outcome into a stored record | It isn't part of the outcome. |
| a property that gives a use case, if its class comes from a package | Only calls and creations are checked. |
| a factory for an `EntityBlueprint<Order>` in another package than the class itself | Use `snippers.stored_namespaces`. |
| an `EntityBlueprint<Order>` in any other project, also in the one that starts the app | The rule only sees the code of its own project. List the namespace of the entities instead. |
| the generic arguments of a class that a stored class inherits from | They often only say what it works with. A stored record's do count. |
| a property without a setter, in a stored record of a referenced project | It looks like a computed one. |

A misspelled name reports nothing at all. Prove your options once: return a stored record from a use case, build, and
undo it. [SNIP1034_UnusableOption](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1034_UnusableOption.md)
finds some of these mistakes by itself.

If several projects share the entities, list their namespace like this and leave `snippers.inner_namespaces` to the
folders that may not see them:

```ini
[*.cs]
snippers.stored_namespaces = Shop.Entities

[src/Shop.Web/**.cs]
snippers.inner_namespaces = Shop.Entities
```
