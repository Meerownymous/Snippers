# SNIP4005_FunctionName: A function is named for what it makes of what

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know from a name what goes into a function and what comes out. A function that you pass as a parameter has no
documentation. If it is called `convert`, the reader has to go back to its declaration.

```csharp
// Breaks the rule
public sealed class OrderBilling(
    Func<IOrders, IInvoices> convert
) : IBilling { }

// Follows it
public sealed class OrderBilling(
    Func<IOrders, IInvoices> ordersAsInvoices
) : IBilling { }
```

The rule checks parameters and fields that are a `Func` from one thing to another, even if its result is in a `Task`.

## What passes

| The function | An example |
| --- | --- |
| answers yes or no, at once or in a task | `Func<Invoice, bool> overdue`, `Func<Invoice, Task<bool>> paid` |
| does something and returns no result | `Func<Invoice, Task> sent` |
| takes nothing, or several things | `Func<DateTime> now`, `Func<int, int, int> sum` |
| returns what its caller picks | `Func<Invoice, T> answer` |

A parameter whose name comes from a base class or an interface passes as well, because the class can't choose it.
