namespace Passes.SNIP1027_UnapprovedException;

// The project's list of exceptions names this file.
#pragma warning disable SNIP1016_NullLiteral
public sealed class Post
{
    public string Title() => null;
}
#pragma warning restore SNIP1016_NullLiteral
