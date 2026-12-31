# SNIP4002_ConstantName: Constants alone are written in capitals

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see from a name whether its value can change. A `const` is fixed when the code compiles, and capitals say so
wherever you read it. If any other member had capitals, it would make the same promise and break it. The rule checks
fields, properties and methods.

```csharp
// Breaks the rule
private const int MaxBodyBytes = 4096;
private readonly int RETRIES = retries;

// Follows it
private const int MAX_BODY_BYTES = 4096;
private readonly int retries = retries;
```

## What passes

- The members of an enumeration.
- A name with one capital letter, such as the `X` of a point.
- A name that comes from a base class or an interface, because the class can't choose it.
