# SNIP1009_RecordBehaviour: A record is pure data

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

A record shows all its values, and two records with the same values are equal. Behaviour belongs in a class, where an
interface names it and another class can take its place. If a record calculates something, every caller is stuck with
that one way.

```csharp
// Breaks the rule
public sealed record Invoice(decimal Net)
{
    public decimal Gross() => Net * 1.19m;
}

// Follows it: the tax is an object that a caller can swap
public sealed record Invoice(decimal Net);

public sealed class GermanTax : ITax
{
    public decimal Gross(Invoice invoice) => invoice.Net * 1.19m;
}
```

The rule reports a method, an operator and a property with a body. An `override` such as `ToString` counts as well.

## What passes

- Values in the parentheses of the record or as properties without a body
- A constructor
- What a source generator adds to a `partial` record
- A member that implements an interface from .NET or a package, such as `Validate` of `IValidatableObject`. The platform
  calls it on the record itself, so it can't move into another class. A member of an interface from your own code is still
  reported.
