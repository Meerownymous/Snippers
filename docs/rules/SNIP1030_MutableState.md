# SNIP1030_MutableState: Nothing changes after it is built

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every caller to see the same object. A field that changes makes an answer depend on who called before, and two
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

The rule reports a field that is not `readonly`, for the compiler then holds the rest. It also reports a member that
writes a parameter of the primary constructor.

## What passes

- A static field, for [SNIP1012_StaticField](SNIP1012_StaticField.md) reports it
- The fields of a `ref struct`
- A write in the constructor itself

## State that has to change

A cache changes by design. Where it keeps its value in a `Lazy<T>` or in a collection, the field stays `readonly`.

## What it cannot see

A `readonly` field may hold a list or an array, and what lies in it can change.
