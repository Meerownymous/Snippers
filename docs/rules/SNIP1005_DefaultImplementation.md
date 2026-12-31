# SNIP1005_DefaultImplementation: An interface member has no body

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An interface says what a caller can ask for, and a class says how it is done. If the interface has a body, every class
that doesn't replace it gets that behaviour without showing it. When we read such a class, we miss a part of what it
does.

```csharp
// Breaks the rule
public interface IInvoice
{
    decimal Net();
    decimal Gross() => Net() * 1.19m;
}

// Follows it: the class decides on the tax
public interface IInvoice
{
    decimal Net();
    decimal Gross();
}
```

If several classes share the same body, put it into one class and let the others wrap that one. The rule reports
methods, operators, properties and events.

## What passes

- A member without a body, including `static abstract`
- A constant and a nested record
