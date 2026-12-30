# SNIP4003_TypeWordComment: A doc comment speaks of the thing itself

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a doc comment to describe what a reader works with. A shop has invoices, and the word "type" describes how the
compiler sees them. The signature already shows that.

```csharp
// Breaks the rule
/// <summary>The store holding entities of type T.</summary>
public interface IStore<T> { }

// Follows it
/// <summary>The store of one entity.</summary>
public interface IStore<T> { }
```

The rule checks the whole doc comment, including its parameters. The rule also works in a project without a
documentation file.

## What passes

- The media type, content type or MIME type of a file, because everybody calls it that.
- Code within the comment: `<c>`, `<code>` and the target of a `<see>`.
- An ordinary comment with `//`.

## If you mean the verb

The rule can't tell the verb "to type" from the noun. For "what a customer types", write "what a customer enters".
