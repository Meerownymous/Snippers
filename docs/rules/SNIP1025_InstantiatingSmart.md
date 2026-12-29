# SNIP1025_InstantiatingSmart: An extension method only instantiates

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every object to have a class that we can find, test and swap. An extension method that does work hides it in
static code. One that makes an object of a lambda invents an object without a class. So it only makes a new object:

- of a class with its name,
- one that it hands to the object it extends, or
- a copy of the object it extends, with a new part.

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

An element of the tuple that the method extends passes too, for a tuple only holds values side by side:
`new JoinedPosts(posts.first, posts.second)`.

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

## A copy with a new part

Where an option fits one class alone, the extension method extends that class and no interface. The compiler then
refuses it on every other object. It makes a new object of the same class from the old one and a new part. So several of
them chain in any order:

```csharp
// Follows it
public sealed record Topic(string Name);

public interface IPosts
{
    string[] Titles();
}

public sealed class GivenPosts(params string[] titles) : IPosts
{
    public GivenPosts(GivenPosts posts, Topic topic) : this(
        [.. posts.Titles(), topic.Name]
    )
    { }

    public string[] Titles() => titles;
}

public static class GivenPostsSmarts
{
    public static GivenPosts About(
        this GivenPosts posts, string topic
    ) =>
        new GivenPosts(posts, new Topic(topic));
}
```

The old object comes first, and one of the others is new. The method may have any name.

## What it reports

| The method | Example |
| --- | --- |
| hands over a lambda | `new AsPosts(id => posts.Post(id))` |
| makes an object of another name | `Trimmed()` with `new CachedPosts(posts)` |
| makes any other call, on a new object too | `new IsLarge(order).Holds()` |
| reads a property | `new GivenPosts(page.Title)` |
| calculates, chooses or awaits | `known ? post : other` |
| has several statements, or none | `var all = posts.All(); return all;` |
