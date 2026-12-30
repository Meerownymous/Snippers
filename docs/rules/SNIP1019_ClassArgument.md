# SNIP1019_ClassArgument: A type argument is an interface or a record

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to swap one class for another without touching the code around it. A `List<RamPost>` only takes one class, and a
`List<IPost>` takes every post. A record is pure data with nothing to swap, so you can use it directly.

```csharp
// Breaks the rule
public List<RamPost> Drafts() => drafts;

// Follows it
public List<IPost> Drafts() => drafts;
```

## What passes

- Structs, enums and delegates pass, and so do the classes of packages and of the SDK: `List<string>`.
- A class may name itself in its contract: `class Price : IEquatable<Price>`.
- An exception and an attribute pass, because C# asks for a class there: `Assert.Throws<PaymentDeclinedException>(…)`.

A class from a project that you reference belongs to your code, so the rule reports it.

## A class that only serves as a name

You may use a class if the generic type has no value of it. There is nothing to swap then, because the class only serves
as a name:

```csharp
public sealed record NoTerms<TQuery>;

// Follows it: the class only says which query the terms are for
public NoTerms<AllPostsQuery> Terms() => new();
```

The rule looks at what the generic type declares: its fields, its members, its base class and its interfaces. A
constraint such as `where T : new()` counts as a use. `ILogger<FilePosts>` and `IClassFixture<Database>` pass, because
neither of them declares a member with its type parameter. The rule always reports a type argument of a method.
