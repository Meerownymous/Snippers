# SNIP1017_OneOfMatch: A OneOf is answered with Match

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A `OneOf` of the NuGet package `OneOf` contains one of several outcomes. We want to handle every outcome where we read
it. `Match` asks for a function for each case, so the compiler tells you if one is missing. `IsT0`, `AsT0` and
`TryPickT0` read one case and skip the others.

```csharp
// Breaks the rule
public decimal Total(OneOf<Invoice, NoInvoice> answer) =>
    answer.IsT0 ? answer.AsT0.Total : 0m;

// Follows it
public decimal Total(OneOf<Invoice, NoInvoice> answer) =>
    answer.Match(invoice => invoice.Total, _ => 0m);
```

The rule also covers a class that derives from `OneOfBase`. If another type has a member with one of these names, it
passes.
