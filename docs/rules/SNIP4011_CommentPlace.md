# SNIP4011_CommentPlace: A doc comment stands where a caller reads it

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the name of a private method to say what it does. With a comment above it, a vague name is easier to accept. And
when the code changes, the comment often doesn't.

```csharp
// Breaks the rule
public sealed class PaidInvoices : IInvoices
{
    /// <summary>The total without its tax.</summary>
    private static decimal Total(decimal total) => total / 1.19m;
}

// Follows it
/// <summary>Invoices that somebody paid.</summary>
public sealed class PaidInvoices : IInvoices
{
    private static decimal TotalWithoutTax(decimal total) =>
        total / 1.19m;
}
```

## Where a doc comment belongs

| Place | Why |
| --- | --- |
| a type, even a nested one | its reader doesn't need another file |
| a member of an interface or an enumeration | it documents every class behind it |
| an extension method | it has no interface where the comment could go |
| a further constructor | it says what is different about it |
| a property of a record | it is a value that callers read |

A constructor counts as a further one if the class also has a primary constructor or another one. In a `partial` class
each constructor passes, because the others may be in another file.
