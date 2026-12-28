#nullable enable
namespace Breaches.SNIP1026_NullableSignature;

public sealed class Post
{
    public string? Title() => default;
}
