using System.Collections.Generic;

namespace Breaches.SNIP2008_GenericLine;

public sealed class Report(Dictionary<string,
    int> pages)
{
    public int Count() => pages.Count;
}
