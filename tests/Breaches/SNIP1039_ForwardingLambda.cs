namespace Breaches.SNIP1039_ForwardingLambda;

public interface IPosts { string Post(int id); }

public abstract class PostsEnvelope(System.Func<int, string> post) : IPosts
{
    public string Post(int id) => post(id);
}

public sealed class TrimmedPosts(IPosts inner) : PostsEnvelope(id => Trimmed(inner, id))
{
    private static string Trimmed(IPosts inner, int id) => inner.Post(id).Trim();
}
