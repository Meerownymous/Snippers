# SNIP3001_SingleReturn: A method holds one return statement

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to find the result of a method in one place. If it has several returns, a reader has to follow each path to its
end to know what comes back.

```csharp
// Breaks the rule
public decimal Rate()
{
    if (total > 100)
        return 0.1m;
    return 0m;
}

// Follows it
public decimal Rate() => total > 100 ? 0.1m : 0m;
```

A conditional or a switch expression chooses the value. If a `try`, a loop or a `catch` finds it, store it in a local
and return that:

```csharp
public Invoice Newest()
{
    var newest = invoices.First();
    foreach (var invoice in invoices)
        if (invoice.Date > newest.Date)
            newest = invoice;
    return newest;
}
```

The rule counts separately for each method, accessor, local function and lambda, and for the statements at the top of a
file.

## What passes

- One `return` in each of them, even if it is a `return;` that leaves early.
- Any number of `yield return` and `yield break`, because an iterator yields each element where it finds it.
