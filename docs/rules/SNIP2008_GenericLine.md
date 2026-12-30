# SNIP2008_GenericLine: Angle brackets that span lines hold one name on each

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to count the names between angle brackets at a glance. If two names share a line in a broken list, they look
like one.

```csharp
// Breaks the rule
var craft = new ConditionalCraft<Order,
    Invoice, Receipt>(order);

// Follows it
var craft = new ConditionalCraft<
    Order,
    Invoice,
    Receipt
>(order);
```

## What passes

- All names on one line.
