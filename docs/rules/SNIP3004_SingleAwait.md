# SNIP3004_SingleAwait: An expression carries one await

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see each point where a method waits. A second `await` in the same expression is hidden among its arguments,
and a debugger stops at one line for both.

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

- One `await` in each arm of a conditional or a `switch` expression, because only one arm runs.
- An `await` in a lambda, because it belongs to the lambda.
