namespace Breaches.SNIP4014_RepeatedNoun;

public interface IPosts { int Count(); }

public sealed class CachedPosts(IPosts inner) : IPosts
{
    public int Count() => inner.Count();
}

public static class CachedPostsSmarts
{
    public static IPosts CachedPosts(this IPosts posts) => new CachedPosts(posts);
}
