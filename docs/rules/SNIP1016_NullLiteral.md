# SNIP1016_NullLiteral: The code holds no null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We do not want to ask at every step whether a value is there. Each check concedes that null might come, so the rule
reports the `null` in `is null` and in `!= null` too. A type of its own names the missing case, for example in a `OneOf`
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

## Null at the border of a third-party API

Some libraries answer null or ask for it. We turn that null into a case of our own where it arises, so it never travels
through our code. The rule passes a `null` in the expression that calls the library:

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

It counts the SDK and every package as third-party, and no project of the code. The signature of the library has to
say that null may come, as `string?` does.

| The null | Reported |
| --- | --- |
| meets the answer of a library in the same expression | no |
| goes to a parameter or a property of a library that takes null | no |
| meets a variable, a parameter or a member of our own | yes |
| meets a type parameter, as in `orders.FirstOrDefault() is null` | yes, for it may come from our own list |
| meets a library that says nothing about null in its signature | yes |

Where a library answers null and the rule cannot see it, a pragma marks the one statement, and a comment names the API:

```csharp
private static OneOf<Order, NoOrder> Parsed(string json) =>
    // System.Text.Json answers null for the JSON literal null.
#pragma warning disable SNIP1016_NullLiteral
    JsonSerializer.Deserialize<Order>(json) switch
    {
        null => new NoOrder(),
        var order => order
    };
#pragma warning restore SNIP1016_NullLiteral
```

[The list of exceptions](SNIP1027_UnapprovedException.md) names the file.

The signs `??` and `!` have rules of their own: [SNIP1023_Coalescing](SNIP1023_Coalescing.md) and
[SNIP1024_NullForgiving](SNIP1024_NullForgiving.md).
