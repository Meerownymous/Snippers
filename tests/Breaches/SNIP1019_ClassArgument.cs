namespace Breaches.SNIP1019_ClassArgument;

public interface IPost { int Size(); }

public sealed class RamPost : IPost
{
    public int Size() => 0;
}

public sealed class Posts
{
    public System.Collections.Generic.List<RamPost> All() => new();
}
