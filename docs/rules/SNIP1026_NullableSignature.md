# SNIP1026_NullableSignature: No signature takes or gives null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We do not model a missing value with null. A `?` behind a type tells every caller to ask whether the value is there, so
the rule reports it.

A collection says the same without null: where it is empty, nothing is there.

```csharp
// Breaks the rule
public interface IBookings { Booking? Last(); }

// Follows it: no booking is an empty array
public interface IBookings { Booking[] Newest(int count); }

public sealed record Booking(Guid BookingId, Guid? GuestId);
```

## A missing case the caller has to handle

A type of its own names the case where a caller must not overlook it, for example in a `OneOf`:

```csharp
// Breaks the rule
public Post? Post(Guid id) =>
    known.Contains(id) ? new Post(id) : default;

// Follows it
public OneOf<Post, NoPost> Post(Guid id) =>
    known.Contains(id) ? new Post(id) : new NoPost(id);
```

## Null of a third-party API

We turn it into a value of our own in the expression that calls the API. An inline if does it in one line:

```csharp
public string Folder() =>
    System.Environment.GetEnvironmentVariable("FOLDER") is { } folder
        ? folder
        : "none";
```

[SNIP1016_NullLiteral](SNIP1016_NullLiteral.md) shows the same with a `switch`.

## What it reports

| The question mark | Reported |
| --- | --- |
| in what a member gives back or takes: `Post?`, `int?`, `Task<Post?>` | yes |
| in a property, a field or a base class | yes |
| in the values of a record: `record Booking(Guid? GuestId)` | no |
| in a signature that an API gives, as in `Compare(string? x, string? y)` of `IComparer<string>` | no |
| in the body of a method, or on a parameter of a lambda | no |
| of an inline if, of `?.` or of `??` | no, and [SNIP1023_Coalescing](SNIP1023_Coalescing.md) reports `??` |

## The values of a record

A record holds what comes from outside, such as from JSON or a database, and there a value may be missing. So its
values may have a `?`. Its methods may not.
