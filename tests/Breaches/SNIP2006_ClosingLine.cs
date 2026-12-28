using System.Collections.Generic;
using System.Linq;

namespace Breaches.SNIP2006_ClosingLine;

public sealed class Report(IEnumerable<string> authors)
{
    public int Count() =>
        authors.Where(
            author => author.Length > 0
        )
            .Count();
}
