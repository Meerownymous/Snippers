# SNIP2003_ConditionalLine: A broken conditional begins a line with each of its signs

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to see both results of a conditional at the same depth. If a conditional spans lines, its condition stays on the
first line, and `?` and `:` each begin a line one level deeper.

```csharp
// Breaks the rule
var total = order.IsPaid ? 0m
    : order.Total;

// Follows it
var total = order.IsPaid
    ? 0m
    : order.Total;
```

If the condition ends in a broken chain, the calls of the chain take the next level. The signs then go one level below
them:

```csharp
var discount = orders.Where(order => order.IsPaid)
    .Count() > 10
        ? 0.1m
        : 0m;
```

## What passes

- A conditional on one line.
- A conditional inside the arm of another one, one level under that arm.

## Options

One level is as wide as the `indent_size` in your `.editorconfig`. If that is missing, the rule takes the `tab_width`,
and without either it takes 4. A tab counts as one level.
