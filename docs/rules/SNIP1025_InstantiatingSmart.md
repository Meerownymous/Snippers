# SNIP1025_InstantiatingSmart: An extension method only instantiates

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every object to have a class that we can find, test and swap. An extension method that does work hides it in
static code. One that makes an object of a lambda invents an object without a class. So it returns a new object of a
class with its name, or hands one to the object it extends, and does nothing else.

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

## An object handed to a chain

Where an object takes in others, an extension method may hand it a new one. It calls one method of the object it
extends, with the new object as its only argument. The name of the class holds the name of the extension method:

```csharp
// Follows it
public interface IStep
{
    string Taken(string text);
}

public interface IChain
{
    IChain Step(IStep step);
}

public sealed class AsStep(Func<string, string> textAsText) : IStep
{
    public string Taken(string text) => textAsText(text);
}

public static class StepSmarts
{
    public static IChain Step(
        this IChain chain, Func<string, string> textAsText
    ) =>
        chain.Step(new AsStep(textAsText));
}
```

What the class may take stays the same, so a lambda is reported here too.

## What it reports

| The method | Example |
| --- | --- |
| hands over a lambda | `new AsPosts(id => posts.Post(id))` |
| makes an object of another name | `Trimmed()` with `new CachedPosts(posts)` |
| makes any other call, on a new object too | `new IsLarge(order).Holds()` |
| reads a property | `new GivenPosts(page.Title)` |
| calculates, chooses or awaits | `known ? post : other` |
| has several statements, or none | `var all = posts.All(); return all;` |
