# SNIP2009_SmartPlace: An extension method stands in the file of the class it makes

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If you open a class, you want to see how to call it. So an extension method that makes an object of a class stands in
the file of that class, below it. The class of the extension methods is `partial`, so every file can add its own method.

```csharp
// Breaks the rule: PostSmarts.cs
public static class PostSmarts
{
    public static IPosts Trimmed(this IPosts posts) =>
        new TrimmedPosts(posts);

    public static IPosts Cached(this IPosts posts) =>
        new CachedPosts(posts);
}
```

```csharp
// Follows it: TrimmedPosts.cs
public sealed class TrimmedPosts(IPosts inner) : IPosts
{
    public string Post(int id) =>
        inner.Post(id)
            .Trim();
}

public static partial class PostSmarts
{
    public static IPosts Trimmed(this IPosts posts) =>
        new TrimmedPosts(posts);
}
```

An extension method makes an object if it returns a new one, or passes one to a method of the object it extends:
`chain.Step(new AsStep(textAsText))`. [SNIP1025_InstantiatingSmart](SNIP1025_InstantiatingSmart.md) says what else it may
do.

## Overloads

The rule reports overloads that make the same class only once. If one of them is in the file of the class, the others
may be in files of their own. If two overloads make two classes, each one belongs to its class.

## What passes

| The extension method | Why |
| --- | --- |
| makes a class of another project or of a package | you can't add to its file |
| makes a class nested in the class of the extension methods | the two already stand together |
| makes a class in another namespace | its file has another namespace, so the parts would be two classes |
| makes no object, such as one that runs what it builds | it belongs to no class |
