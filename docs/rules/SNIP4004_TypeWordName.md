# SNIP4004_TypeWordName: A name leaves the word type out

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a name to say what the thing is. The signature already says that something is a type. If the name repeats that,
the reader still has to ask what you mean.

```csharp
// Breaks the rule
public void Print(IInvoice[] types) { }

// Follows it
public void Print(IInvoice[] invoices) { }
```

The rule checks the name of everything that the code declares, from a class down to the parameter of a lambda.

## What passes

- A media type, content type or MIME type: `MediaType`, `contentType`, `mimeType`, `MEDIA_TYPE`.
- Another word that begins the same way, such as `typed` or `TypeScript`.
- A name that comes from a base class or an interface. The rule reports it once, where it was chosen.
