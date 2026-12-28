namespace Breaches.SNIP1003_InterfaceRequired;

public sealed class FilePosts
{
    public string[] Titles() => System.IO.Directory.GetFiles("posts");
}
