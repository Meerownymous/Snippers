# STRICT1026: No signature takes or gives null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We do not model a missing value with null. A `?` behind a type tells every caller to ask whether the value is there. The
rule reports it, and a type of its own names the missing case.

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

[STRICT1016](STRICT1016.md) shows the same with a `switch`.

## What it reports

| The question mark | Reported |
| --- | --- |
| in what a member gives back or takes: `Post?`, `int?`, `Task<Post?>` | yes |
| in a property, a field, a record or a base class | yes |
| in a signature that an API gives, as in `Compare(string? x, string? y)` of `IComparer<string>` | no |
| in the body of a method, or on a parameter of a lambda | no |
| of an inline if, of `?.` or of `??` | no, and [STRICT1023](STRICT1023.md) reports `??` |

A record that a library fills from outside, such as from JSON, may need a `?`. A pragma marks it, and a comment names
the library.
