# SNIP1025_InstantiatingSmart: An extension method only instantiates

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want every object to have a class that we can find, test and swap. If an extension method does work, that work is
hidden in static code. If it builds an object from a lambda, that object has no class of its own. So an extension method
only makes a new object:

- of a class with its name,
- one that it passes to the object it extends, or
- a copy of the object it extends, with a new part.

```csharp
// Breaks the rule
public static partial class PostSmarts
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

public static partial class TrimmedPostSmarts
{
    public static IPosts Trimmed(this IPosts posts) =>
        new TrimmedPosts(posts);
}
```

## The name of the class

The class has the name of the method, and you may add a noun after it. Both names may start with `As`, and you can also
leave it out:

| Method | Class |
| --- | --- |
| `Trimmed()` | `Trimmed`, `TrimmedPosts`, `AsTrimmed` |
| `AsPosts()` | `AsPosts`, `Posts` |

## What the class may take

A parameter, a constant, a static member, a method such as `posts.Post`, and a new object or an array of these.

An element of the tuple that the method extends passes too, because a tuple only holds values side by side:
`new JoinedPosts(posts.first, posts.second)`.

The new object may be converted implicitly to what the method returns, such as a `OneOf`. It may not convert itself by an
operator of its own class, because that operator could do work that nobody sees:

```csharp
// Breaks the rule
public sealed record ReadPost(IPosts Posts)
{
    public static implicit operator Task<string>(ReadPost read) =>
        Task.FromResult(read.Posts.Post(1));
}

public static partial class ReadPostSmarts
{
    public static Task<string> Read(this IPosts posts) =>
        new ReadPost(posts);
}
```

The rule also checks the methods and properties of an `extension(…)` block of C# 14, and its operators pass.

## Passing a new object to a chain

If an object takes in others, an extension method may pass it a new one. It calls one method of the object it extends,
and the new object is the only argument. The name of the class contains the name of the extension method:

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

public static partial class StepSmarts
{
    public static IChain Step(
        this IChain chain, Func<string, string> textAsText
    ) =>
        chain.Step(new AsStep(textAsText));
}
```

The class may take the same things as above, so the rule reports a lambda here too.

## A copy with a new part

If an option only fits one class, the extension method extends that class and no interface. The compiler then refuses it
on every other object. The method makes a new object of the same class from the old one and a new part. So you can chain
several of them in any order:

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

public static partial class GivenPostsSmarts
{
    public static GivenPosts About(
        this GivenPosts posts, string topic
    ) =>
        new GivenPosts(posts, new Topic(topic));
}
```

The old object comes first, and at least one of the others is new. The method may have any name.

## What the rule reports

| The method | Example |
| --- | --- |
| makes an object that converts itself | `new ReadPost(posts)`, returned as a `Task` |
| passes a lambda | `new AsPosts(id => posts.Post(id))` |
| makes an object with another name | `Trimmed()` with `new CachedPosts(posts)` |
| makes any other call, even on a new object | `new IsLarge(order).Holds()` |
| reads a property | `new GivenPosts(page.Title)` |
| calculates, chooses or awaits | `known ? post : other` |
| has several statements, or none | `var all = posts.All(); return all;` |
