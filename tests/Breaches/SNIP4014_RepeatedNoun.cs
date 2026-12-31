namespace Breaches.SNIP4014_RepeatedNoun;

public interface IPosts { int Count(); }

public sealed class CachedPosts(IPosts inner) : IPosts
{
    public int Count() => inner.Count();
}

public static class CachedPostsSmarts
{
    // The unit tests run on a compiler without extension blocks, so only this file proves them.
    extension(IPosts posts)
    {
        public IPosts CachedPosts() => new CachedPosts(posts);
    }
}
