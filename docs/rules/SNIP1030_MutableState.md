# SNIP1030_MutableState: Nothing changes after it is built

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every caller to see the same object. If a field changes, the answer depends on who called before, and two
threads get in each other's way.

```csharp
// Breaks the rule
public sealed class PaidInvoices(int count) : IInvoices
{
    private int paid;

    public void Pay() => paid++;
}

// Follows it
public sealed class PaidInvoices(int count) : IInvoices
{
    public IInvoices WithOneMore() => new PaidInvoices(count + 1);
}
```

The rule reports a field that isn't `readonly`. Once it is, the compiler does the rest. The rule also reports a member
that writes to a parameter of the primary constructor.

## What passes

- A static field, because [SNIP1012_StaticField](SNIP1012_StaticField.md) reports it
- The fields of a `ref struct`
- A write in the constructor itself

## State that has to change

A cache changes by design. If it keeps its value in a `Lazy<T>` or in a collection, the field stays `readonly`.

## What the rule can't see

A `readonly` field may contain a list or an array, and its content can change.
