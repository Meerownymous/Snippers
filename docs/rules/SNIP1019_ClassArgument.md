# SNIP1019_ClassArgument: A type argument is an interface or a record

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to swap one class for another without touching the code around it. A `List<RamPost>` takes one class alone, and
a `List<IPost>` takes every post. A record is pure data with nothing to swap, so it stands for itself.

```csharp
// Breaks the rule
public List<RamPost> Drafts() => drafts;

// Follows it
public List<IPost> Drafts() => drafts;
```

## What passes

- Structs, enums and delegates pass, and so do the classes of packages and of the SDK: `List<string>`.
- A class may name itself in its contract: `class Price : IEquatable<Price>`.
- An exception and an attribute pass, for C# asks for a class there: `Assert.Throws<PaymentDeclinedException>(…)`.

A class of a project that you reference belongs to your code, so the rule reports it.

## A class that only names

A class may stand where the generic type has no value of it. Nothing there could be swapped, for the class serves as a
name alone:

```csharp
public sealed record NoTerms<TQuery>;

// Follows it: the name tells one query's terms from another's
public NoTerms<AllPostsQuery> Terms() => new();
```

The rule reads what the generic type declares: its fields, its members, its base class and its interfaces. A constraint
such as `where T : new()` counts as a use. `ILogger<FilePosts>` and `IClassFixture<Database>` pass, for neither declares
a member of its type parameter. A type argument of a method is always reported.
