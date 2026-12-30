# SNIP1021_Cast: No object is cast

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to check the type of every object. With a cast or an `as`, the check only happens when the program
runs, and a wrong one fails there.

```csharp
// Breaks the rule
public IPosts Cached() =>
    ((IPosts<Draft>)new AsPosts<Draft>(drafts)).Cached();

// Follows it
public IPosts Cached() =>
    new AsPosts<Draft>(drafts)
        .Cached<Draft>();
```

A cast to a base class or to an interface counts too. You can get that type without a cast, with an assignment or a type
argument.

## What passes

- You can convert a value: `(int)someLong`, `(int)DayOfWeek.Monday`. A conversion that a type declares itself passes
  too.
- You can use a cast to give a lambda or a method its type: `(Func<int>)(() => 42)`.

The rule does report taking a value out of an `object`, as in `(int)someObject`, because its type only shows when the
program runs.
