# SNIP4014_RepeatedNoun: An extension method leaves out the noun of its object

| Tolerant | Harsh |
| --- | --- |
| warning | error |

When we call an extension method, the object in front of the dot already says what it is. In `posts.CachedPosts()`, we
read "posts" twice. `posts.Cached()` says the same in fewer words.

```csharp
public interface IPosts { string Post(int id); }

public sealed class CachedPosts(IPosts inner) : IPosts
{
    public string Post(int id) => inner.Post(id);
}

// Breaks the rule
public static partial class CachedPostsSmarts
{
    public static IPosts CachedPosts(this IPosts posts) =>
        new CachedPosts(posts);
}

// Follows it
public static partial class CachedPostsSmarts
{
    public static IPosts Cached(this IPosts posts) =>
        new CachedPosts(posts);
}
```

The class keeps its noun, because its name is also read alone.
[SNIP1025_InstantiatingSmart](SNIP1025_InstantiatingSmart.md) accepts the short name of the method for it.

## When the noun stays

The rule only reports a method that returns the same kind of object as the one it extends. It compares the last word of
both names, such as `Posts` of an `IPosts`. Even then, the noun stays in these cases:

| Case | Example |
| --- | --- |
| Another argument has the noun too, itself or as an element. | `posts.JoinedPosts(otherPosts)` |
| The object already has a member with the short name. | `posts.AllPosts()` next to a method `All()` of `IPosts` |
| A preposition or a conjunction needs it. | `posts.WithoutPosts(ids)` |
| The method turns the object into its interface. | `pages.AsPosts()` |
| The method sets an option of a class and returns the same class. | `limit.IgnoringUserLimit()` |

## Further cases

| Case | Result |
| --- | --- |
| A function that only receives the noun, such as the `Func<IPosts, bool>` in `posts.FilteredPosts(isShown)` | reported |
| A method that returns another kind of object, such as `post.PostLink()` | passes |
| A method that returns a `Task<IPosts>`, an `IPosts[]` or a type parameter | passes |
| A method of an `extension(…)` block of C# 14 | reported |
| A property of an `extension(…)` block | passes |
