# SNIP1039_ForwardingLambda: The lambda of an envelope contains the main logic

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If a class passes a lambda to its envelope, that lambda is what the class does. We want to read it right there. If the
lambda only calls one private method, we have to look for the logic further down, and the method's name tells us nothing
new.

```csharp
public interface IPosts { string Post(int id); }

public abstract class PostsEnvelope(Func<int, string> post) : IPosts
{
    public string Post(int id) => post(id);
}

// Breaks the rule
public sealed class TrimmedPosts(IPosts inner)
    : PostsEnvelope(id => Trimmed(inner, id))
{
    private static string Trimmed(IPosts inner, int id) =>
        inner.Post(id)
            .Trim();
}

// Follows it
public sealed class TrimmedPosts(IPosts inner)
    : PostsEnvelope(id =>
        inner.Post(id)
            .Trim()
    );
```

The rule also reports these forms:

| Form | Example |
| --- | --- |
| an `await`, with or without `ConfigureAwait` | `async id => await Trimmed(inner, id).ConfigureAwait(false)` |
| a block with one statement | `id => { return Trimmed(inner, id); }` |
| the method itself | `PostsEnvelope(Trimmed)` |

## What passes

| Case | Example or reason |
| --- | --- |
| a private method for a part of the work | `id => Shortened(inner.Post(id))` |
| a lambda that does something with the result | `id => Trimmed(inner, id).ToUpper()` |
| several functions of the class for one envelope | the names of the methods give an overview of a long constructor |
| an argument that is more than a value the lambda already has | `id => Trimmed(texts[0], id)`, `Trimmed(new[] { id })`, `Trimmed((long)id)` |
| a lambda inside another object | `PostsEnvelope(new AsPosts(id => Trimmed(inner, id)))` |
| a method that the class names in more than one place, as a recursive one does | the lambda can't replace it |
| an iterator | a lambda can't contain `yield` |
| a generic method | a lambda has no type parameters |
| a method that a source generator writes | its body isn't in your code |

An envelope is a base class whose name ends in `Envelope`.
