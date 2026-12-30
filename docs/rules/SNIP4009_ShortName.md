# SNIP4009_ShortName: A name holds four words at most

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a name at a glance, and a reader can take in four words at once. The folder and the signature say the
rest, so a longer name mostly repeats them.

```csharp
// Breaks the rule: the parameter says whose invoices
public sealed class PostgresOverdueInvoicesByCustomerQuery(
    Guid customerId
) : IQuery { }

// Follows it
public sealed class PostgresOverdueInvoicesQuery(
    Guid customerId
) : IQuery { }
```

Several capitals in a row are one word, and a number belongs to the word before it. `Utf8JsonOrders` has three words.

## What passes

- The name of a test that xunit runs, because it is a sentence.
- The `Tests` of a test class and the `I` of an interface, which don't count.
- A name that comes from a base class or an interface. The rule reports it once, where it was chosen.
