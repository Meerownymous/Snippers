#nullable enable
namespace Breaches.SNIP1024_NullForgiving;

public sealed class Post
{
    public string Title(string? title) => title!;
}
