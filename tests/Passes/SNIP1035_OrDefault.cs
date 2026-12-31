using System.Linq;
using OneOf;

namespace Passes.SNIP1035_OrDefault;

public sealed record NoTitle(int PostCount);

public sealed class Post
{
    public OneOf<string, NoTitle> First(string[] titles) =>
        titles
            .Select<string, OneOf<string, NoTitle>>(title => title)
            .FirstOrDefault(new NoTitle(titles.Length));
}
