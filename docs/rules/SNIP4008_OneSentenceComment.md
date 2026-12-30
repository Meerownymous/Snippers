# SNIP4008_OneSentenceComment: A doc comment is one short sentence

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a reader to understand an object at a glance. If you only have one sentence, you have to say what the object is.
How it works then stays in the code, where you can change it without touching the comment.

```csharp
// Breaks the rule
/// <summary>An HTTP client. It wraps the given client and sends
/// the given request again.</summary>
public sealed class RetryingClient : IClient { }

// Follows it
/// <summary>An HTTP client that sends a failed request again.
/// </summary>
public sealed class RetryingClient : IClient { }
```

The rule checks the `<summary>` and the `<remarks>` separately. It reports three things:

- several sentences
- more than 25 words, where a piece of code or a reference counts as one
- "the given" more than once

The rule also works in a project without a documentation file.

## Your own exceptions

A central interface may need more than one sentence. List it in the `.editorconfig`, and its remarks have no limit:

```ini
[*.cs]
snippers.interfaces_with_remarks = IOrders, IPosts
```

Its summary stays one sentence, and so do the comments of its members.
