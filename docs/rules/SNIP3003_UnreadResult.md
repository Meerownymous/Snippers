# SNIP3003_UnreadResult: A method whose result nobody reads gives back none

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a signature to say what its callers need. If nobody reads a result, we still go and look for somebody who does.

```csharp
// Breaks the rule
public sealed class PaidInvoices(List<int> paid) : IInvoices
{
    public void Pay(int number)
    {
        Added(number);
    }

    private int Added(int number)
    {
        paid.Add(number);
        return paid.Count;
    }
}

// Follows it
public sealed class OpenInvoices(List<int> open) : IInvoices
{
    public void Pay(int number)
    {
        Remove(number);
    }

    private void Remove(int number) => open.Remove(number);
}
```

The rule checks all calls of a private method. It reports the method if each of them drops the result: as a statement,
after an `await`, or into a discard `_`. If you pass on a `Task<T>` as a plain `Task`, its result is lost too.

## What passes

- A method with at least one caller that reads the result
- A method that nobody calls, because the compiler's `IDE0051` reports it
- A method passed by its name, as in `posts.Select(Shortened)`
- A public method, because its callers may be in another project
