namespace Passes.SNIP4014_RepeatedNoun;

public interface IPosts { int Count(); }

public sealed class CachedPosts(IPosts inner) : IPosts
{
    public int Count() => inner.Count();
}

public static class CachedPostsSmarts
{
    extension(IPosts posts)
    {
        public IPosts Cached() => new CachedPosts(posts);
    }
}
