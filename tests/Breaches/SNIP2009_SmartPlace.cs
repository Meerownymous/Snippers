namespace Breaches.SNIP2009_SmartPlace;

public interface IPosts { string Post(int id); IPosts With(IPosts more); }

public sealed class TrimmedPosts(IPosts inner) : IPosts
{
    public string Post(int id) =>
        inner.Post(id)
            .Trim();

    public IPosts With(IPosts more) => more;
}

public static class PostSmarts
{
    extension(IPosts posts)
    {
        public IPosts Trimmed => posts.With(new TrimmedPosts(posts));
    }
}
