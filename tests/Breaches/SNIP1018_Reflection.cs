namespace Breaches.SNIP1018_Reflection;

public sealed class Post
{
    public object Made() => System.Activator.CreateInstance(typeof(Post));
}
