# SNIP4011_CommentPlace: A doc comment stands where a caller reads it

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the name of a private method to say what it does. A comment above it lets a vague name stand, and it stays
behind when the code changes.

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

## Where a doc comment stands

| Place | Why |
| --- | --- |
| a type, a nested one too | its reader needs no other file |
| a member of an interface or an enumeration | it documents every class behind it |
| an extension method | it has no interface to carry it |
| a further constructor | it says what is different about it |
| a property of a record | it is a value that callers read |

A constructor counts as a further one beside a primary constructor or another one. In a `partial` class each one
passes, for the others may lie in another file.
