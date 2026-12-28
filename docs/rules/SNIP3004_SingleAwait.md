# SNIP3004_SingleAwait: An expression carries one await

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to see each pause of a method. A second `await` in the same expression hides among its arguments, and a
debugger stops at one line for both.

```csharp
// Breaks the rule
public async Task<Invoice> Paid(int number) =>
    await payments.Pay(await invoices.Invoice(number));

// Follows it
public async Task<Invoice> Paid(int number)
{
    var invoice = await invoices.Invoice(number);
    return await payments.Pay(invoice);
}
```

## What passes

- One `await` in each arm of a conditional or a `switch` expression, for one arm alone runs.
- An `await` in a lambda, for it belongs to the lambda.
