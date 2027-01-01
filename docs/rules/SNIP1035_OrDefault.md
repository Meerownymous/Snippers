# SNIP1035_OrDefault: A search names its missing case

| Tolerant | Harsh |
| --- | --- |
| warning | error |

`FirstOrDefault()` returns null if it finds nothing, or `0` for a number, so a missing price looks like a price of 0.
We model the code so that null never occurs and no `if` has to check for it.

The code below only shows examples of how to do that. Any other form without null and without a check is just as good.

## Example: nobody needs to know

If it doesn't matter whether there is an element, a loop over at most one is enough:

```csharp
// Breaks the rule
public void Remind(IEnumerable<Invoice> overdue)
{
    var invoice = overdue.FirstOrDefault();
    if (invoice != null)
        mails.Send(invoice);
}

// Follows it
public void Remind(IEnumerable<Invoice> overdue)
{
    foreach (var invoice in overdue.Take(1))
        mails.Send(invoice);
}
```

## Example: the caller has to know

If the caller has to handle the missing case, the query can return it as a type of its own. Each element becomes a `OneOf`
of the NuGet package `OneOf`, and the missing case is the default:

```csharp
// Breaks the rule
public OneOf<Invoice, NoInvoice> Invoice(Guid orderId)
{
    var found = invoices.FirstOrDefault(
        invoice => invoice.OrderId == orderId
    );
    return found is null ? new NoInvoice(orderId) : found;
}

// Follows it
public OneOf<Invoice, NoInvoice> Invoice(Guid orderId) =>
    invoices
        .Where(invoice => invoice.OrderId == orderId)
        .Select<Invoice, OneOf<Invoice, NoInvoice>>(invoice => invoice)
        .FirstOrDefault(new NoInvoice(orderId));
```

The caller then handles both cases with `Match`, as [SNIP1017_OneOfMatch](SNIP1017_OneOfMatch.md) shows. If the elements
are interfaces, write `OneOf<IInvoice, NoInvoice>.FromT0(invoice)`, because C# doesn't convert an interface implicitly.

## Example: a database

Entity Framework can't translate a `OneOf` to SQL, and its `FirstOrDefaultAsync` takes no default. You can load at
most one row and name the missing case afterwards:

```csharp
// Follows it
public async Task<OneOf<Invoice, NoInvoice>> Invoice(Guid orderId) =>
    (await invoices
        .Where(invoice => invoice.OrderId == orderId)
        .Take(1)
        .ToListAsync()
    ).Select<Invoice, OneOf<Invoice, NoInvoice>>(invoice => invoice)
        .FirstOrDefault(new NoInvoice(orderId));
```

## Example: a dictionary

`TryGetValue` tells you whether the key is there, so no null occurs:

```csharp
// Follows it
public OneOf<Invoice, NoInvoice> Invoice(Guid orderId) =>
    invoices.TryGetValue(orderId, out var invoice)
        ? invoice
        : new NoInvoice(orderId);
```

## What the rule reports

It checks every method of a library or the SDK whose name ends in `OrDefault` or `OrDefaultAsync`.

| The call | Reported |
| --- | --- |
| `FirstOrDefault()`, `LastOrDefault()`, `SingleOrDefault()`, `ElementAtOrDefault(2)` | yes |
| `GetValueOrDefault(key)` of a dictionary | yes |
| `FirstOrDefault() is { } invoice`, where a check follows at once | yes |
| `FirstOrDefault(defaultValue: default)` | yes |
| `FirstOrDefault()` inside a query that becomes SQL | yes, `Take(1)` works there |
| `FirstOrDefault(new NoInvoice(orderId))`, `FirstOrDefault("Untitled")` | no |
| `GetValueOrDefault()` of a value such as `int?` | no |
| a method of your own code | no, but [SNIP1026_NullableSignature](SNIP1026_NullableSignature.md) reports the `?` in its signature |

`ElementAtOrDefault` has no overload for the missing case. `Skip(2)` and `FirstOrDefault` with a default do the same.

The rule can't see other methods that return null for a missing element, such as `List.Find`, `MinBy` and `FindAsync` of
Entity Framework.
