# STRICT1025: An extension method only instantiates

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every object to have a class that we can find, test and swap. An extension method that does work hides it in
static code. One that makes an object of a lambda invents an object without a class. So it returns a new object of a
class with its name, and does nothing else.

```csharp
// Breaks the rule
public static class PostSmarts
{
    public static IPosts Trimmed(this IPosts posts) =>
        new AsPosts(id => posts.Post(id).Trim());
}

// Follows it
public sealed class TrimmedPosts(IPosts inner) : IPosts
{
    public string Post(int id) =>
        inner.Post(id)
            .Trim();
}

public static class TrimmedPostSmarts
{
    public static IPosts Trimmed(this IPosts posts) =>
        new TrimmedPosts(posts);
}
```

## The name of the class

The class has the name of the method, and a noun may follow. An `As` ahead of either name is optional:

| Method | Class |
| --- | --- |
| `Trimmed()` | `Trimmed`, `TrimmedPosts`, `AsTrimmed` |
| `AsPosts()` | `AsPosts`, `Posts` |

## What the class may take

A parameter, a constant, a static member, a method such as `posts.Post`, and a new object or an array of these.

The new object may turn into what the method returns by itself, such as a `OneOf`. The rule also holds the methods and
properties of an `extension(…)` block of C# 14, and passes its operators.

## What it reports

| The method | Example |
| --- | --- |
| hands over a lambda | `new AsPosts(id => posts.Post(id))` |
| makes an object of another name | `Trimmed()` with `new CachedPosts(posts)` |
| makes a call, on a new object too | `new IsLarge(order).Holds()` |
| reads a property | `new GivenPosts(page.Title)` |
| calculates, chooses or awaits | `known ? post : other` |
| has several statements, or none | `var all = posts.All(); return all;` |
