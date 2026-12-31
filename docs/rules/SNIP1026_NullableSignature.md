# SNIP1026_NullableSignature: No signature takes or gives null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We don't use null for a missing value. A `?` after a type tells every caller to check whether the value is there, so the
rule reports it.

A collection says the same without null: if it is empty, nothing is there.

```csharp
// Breaks the rule
public interface IBookings { Booking? Last(); }

// Follows it: no booking is an empty array
public interface IBookings { Booking[] Newest(int count); }

public sealed record Booking(Guid BookingId, Guid? GuestId);
```

## A missing case the caller has to handle

If a caller must not overlook the case, give it its own type, for example in a `OneOf`:

```csharp
// Breaks the rule
public Post? Post(Guid id) =>
    known.Contains(id) ? new Post(id) : default;

// Follows it
public OneOf<Post, NoPost> Post(Guid id) =>
    known.Contains(id) ? new Post(id) : new NoPost(id);
```

## Null from a third-party API

We turn it into a value of our own in the expression that calls the API. A conditional does it in one expression:

```csharp
public string Folder() =>
    System.Environment.GetEnvironmentVariable("FOLDER") is { } folder
        ? folder
        : "none";
```

[SNIP1016_NullLiteral](SNIP1016_NullLiteral.md) shows the same with a `switch`.

## What the rule reports

| The question mark | Reported |
| --- | --- |
| in what a member returns or takes: `Post?`, `int?`, `Task<Post?>` | yes |
| in a property, a field or a base class | yes |
| in the values of a record: `record Booking(Guid? GuestId)` | no |
| in a signature that an API dictates, as in `Compare(string? x, string? y)` of `IComparer<string>` | no |
| in the body of a method, or on a parameter of a lambda | no |
| of a conditional, of `?.` or of `??` | no, but [SNIP1023_Coalescing](SNIP1023_Coalescing.md) reports `??` |

## The values of a record

A record contains data from outside, such as from JSON or a database, and a value may be missing there. So its values
may have a `?`. Its methods may not.
