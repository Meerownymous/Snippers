# SNIP1016_NullLiteral: The code holds no null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Nobody wants to check at every step whether a value is there. Each check admits that null might come, so the rule also
reports the `null` in `is null` and in `!= null`. Give the missing case its own type instead, for example in a `OneOf`
of the NuGet package `OneOf`. Its `Match` makes the caller handle it.

```csharp
// Breaks the rule
public Invoice? Invoice(Guid orderId) =>
    paid.Contains(orderId)
        ? new Invoice(orderId)
        : null;

// Follows it
public OneOf<Invoice, NoInvoice> Invoice(Guid orderId) =>
    paid.Contains(orderId)
        ? new Invoice(orderId)
        : new NoInvoice(orderId);
```

## Null from a third-party API

Some libraries return null or ask for it. We turn that null into a case of our own right where it appears, so it never
travels through our code. The rule accepts a `null` in the expression that calls the library:

```csharp
public string Folder() =>
    System.Environment.GetEnvironmentVariable("FOLDER") switch
    {
        null => "none",
        var folder => folder
    };

public void Forget() =>
    System.Environment.SetEnvironmentVariable("FOLDER", null);
```

The SDK and every package count as third-party, and your own projects never do. The signature of the library has to say
that null may come, as `string?` does.

| The null | Reported |
| --- | --- |
| is compared with what a library returns, in the same expression | no |
| goes to a parameter or a property of a library that takes null | no |
| is compared with a variable, a parameter or a member of our own | yes |
| is compared with a type parameter, as in `orders.FirstOrDefault() is null` | yes, because it may come from our own list |
| is compared with a library value whose signature says nothing about null | yes |

If a library returns null and the rule can't see it, mark that one statement with a pragma, and name the API in a
comment:

```csharp
private static OneOf<Order, NoOrder> Parsed(string json) =>
    // System.Text.Json returns null for the JSON literal null.
#pragma warning disable SNIP1016_NullLiteral
    JsonSerializer.Deserialize<Order>(json) switch
    {
        null => new NoOrder(),
        var order => order
    };
#pragma warning restore SNIP1016_NullLiteral
```

Add the file to [the list of exceptions](SNIP1027_UnapprovedException.md).

The operators `??` and `!` have their own rules: [SNIP1023_Coalescing](SNIP1023_Coalescing.md) and
[SNIP1024_NullForgiving](SNIP1024_NullForgiving.md).
