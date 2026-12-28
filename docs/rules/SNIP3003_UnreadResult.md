# SNIP3003_UnreadResult: A method whose result nobody reads gives back none

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a signature to say what its callers need. A result that nobody reads makes us look for the one who does.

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

The rule reads all calls of a private method. It reports the method if each of them drops the result: as a statement,
behind an `await`, or into a discard `_`. A `Task<T>` that is handed on as a bare `Task` loses its result too.

## What passes

- A method with one caller that reads the result
- A method that nobody calls, for the compiler's `IDE0051` reports it
- A method handed on by its name, as in `posts.Select(Shortened)`
- A public method, for its callers may lie in another project
