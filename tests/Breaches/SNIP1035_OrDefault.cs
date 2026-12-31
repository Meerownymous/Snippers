using System.Linq;

namespace Breaches.SNIP1035_OrDefault;

public sealed class Post
{
    public bool IsFirst(string[] titles, string title) => titles.FirstOrDefault() == title;
}
