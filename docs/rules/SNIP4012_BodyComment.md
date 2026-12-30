# SNIP4012_BodyComment: The names in a body tell its steps

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want the code to explain itself. A comment in a body mostly says what a better name would say, and no compiler
notices when it is no longer true.

```csharp
// Breaks the rule
public sealed class PaidInvoices : IInvoices
{
    public decimal Total(decimal total)
    {
        // Take the tax off.
        return total / 1.19m;
    }
}

// Follows it
public sealed class PaidInvoices : IInvoices
{
    public decimal Total(decimal total) => WithoutTax(total);

    private static decimal WithoutTax(decimal total) => total / 1.19m;
}
```

The rule checks `//` and `/* */` everywhere inside a type, even above its members. Comments on neighbouring lines count
as one.

## What passes

- A comment next to a `#pragma warning`, because it gives the reason for the exception
- A comment above a type, an interface member, an extension method or a further constructor
- A doc comment, because [SNIP4011_CommentPlace](SNIP4011_CommentPlace.md) checks those

## A line that needs a warning

Some lines are easy to break with an edit, and no test can show it. Keep the comment on such a line, and mark it with a
pragma.
