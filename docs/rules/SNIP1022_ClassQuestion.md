# SNIP1022_ClassQuestion: No object is asked for its type

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a new class to fit in without a search for every place that asks what an object is. A type test misses the class
that comes next, and the compiler says nothing. A method of the interface has to be answered by each class.

```csharp
// Breaks the rule
public decimal Fee(IPayment payment) =>
    payment is CardPayment ? 0.3m : 0m;

// Follows it: each payment answers for itself
public decimal Fee(IPayment payment) =>
    payment.Fee();
```

The rule reports an `is` with a type, a pattern that names one, a `case` on one, and a call of `GetType()`. It also
reports `OfType` and `Cast` on a collection of one object, for they ask the same in other words:

```csharp
// Breaks the rule
public bool IsCard(IPayment payment) =>
    new[] { payment }.OfType<CardPayment>().Any();
```

## What passes

- A pattern on a value passes: `is false`, `is { Length: 0 }`, `is OrderState.Paid`.
- `nameof` and `typeof` pass, for the compiler knows their answer.
- A `catch` that names its exception passes: `catch (IOException)`.
- `OfType` passes on a collection of many, as `payments.OfType<CardPayment>()`, and where it only leaves null out, as
  `new[] { folder }.OfType<string>()` for a `string? folder`.

## A third-party API

Some libraries tell their objects apart by class alone, and no method answers for them. We may ask there, close to the API:

```csharp
public bool IsExtension(ISymbol member) =>
    member is IMethodSymbol { IsExtensionMethod: true };
```

- A value of a package may be asked for another class of a package, as Roslyn needs it.
- An expression of `System.Linq.Expressions` may be asked for its kind.
- An exception may be asked for its class, one of our own too.

A value declared as `object` stays reported, and so does every other class of .NET, such as a list or a stream.

## What it cannot see

The rule sees a collection of one object where the call makes it. One that a variable holds passes unseen.

## Equals asks for a type

`Equals(object? obj)` takes any object and has to ask what it is. The rule reports it, for a record compares its values
without a line of ours. The compiler generates that `Equals` and keeps it in step with the values:

```csharp
// Breaks the rule
public sealed class Price(decimal amount) : IPrice
{
    private readonly decimal amount = amount;

    public override bool Equals(object? obj) =>
        obj is Price other && other.amount == amount;
}

// Follows it
public sealed record Price(decimal Amount);
```

A `record struct` does the same for a struct. Where it has to stay a class, a pragma marks the method, for .NET fixes
its signature:

```csharp
// .NET hands Equals an object.
#pragma warning disable SNIP1022_ClassQuestion
public override bool Equals(object? obj) =>
    obj is Price other && other.amount == amount;
#pragma warning restore SNIP1022_ClassQuestion
```

## Several outcomes

Where a method answers one of several things, a `OneOf` names them all and `Match` handles each case:
[SNIP1017_OneOfMatch](SNIP1017_OneOfMatch.md). A type pattern on its `Value` passes where it names a case, as in
`outcome is { Value: StalePlan }` or a `switch` on `outcome.Value`. The type of the `OneOf` names every case, so no
class comes next unseen. A class of a case stays reported, such as `CardPayment` in a `OneOf<IPayment, Error>`.
