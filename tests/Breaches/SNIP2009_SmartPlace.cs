namespace Breaches.SNIP2009_SmartPlace;

public interface IPosts { string Post(int id); }

public sealed class TrimmedPosts(IPosts inner) : IPosts
{
    public string Post(int id) =>
        inner.Post(id)
            .Trim();
}

public static class PostSmarts
{
    extension(IPosts posts)
    {
        public IPosts Trimmed() => new TrimmedPosts(posts);
    }
}
