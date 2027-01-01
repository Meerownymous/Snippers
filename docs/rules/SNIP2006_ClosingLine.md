# SNIP2006_ClosingLine: A call follows the closing line before it

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want a closing line to lead to the next step. Then a chain with long arguments doesn't need a whole line for a `)`. A
closing line only has closing signs, and the next call goes right after them.

```csharp
// Breaks the rule
var total = orders.Aggregate(
    0,
    (sum, order) => sum + order.Total
)
    .ToString();

// Follows it
var total = orders.Aggregate(
    0,
    (sum, order) => sum + order.Total
).ToString();
```

The rule treats `)`, `]` and `}` the same, and a `?.` like a `.`.

## What passes

- A call on its own line, if the line above has more than closing signs.
- A call below a comment or a directive that follows the closing line.
- A call below the last quotes of a raw string.
