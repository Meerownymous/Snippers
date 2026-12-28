# STRICT4012: The names in a body tell its steps

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want the code to explain itself. A comment in a body mostly says what a better name would say, and no compiler
notices when it turns false.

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

The rule reads `//` and `/* */` everywhere inside a type, above its members too. Neighbouring lines count as one
comment.

## What passes

- A comment beside a `#pragma warning`, for it gives the reason of the exception
- A comment above a type, an interface member, an extension method or a further constructor
- A doc comment, for [STRICT4011](STRICT4011.md) reads those

## A line that needs its warning

Some lines break by a likely edit, and no test can show it. Such a comment stays, and a pragma marks it.
