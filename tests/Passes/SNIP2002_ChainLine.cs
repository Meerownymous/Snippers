using System.Collections.Generic;
using System.Linq;

namespace Passes.SNIP2002_ChainLine;

public sealed class Report(IEnumerable<string> authors)
{
  public int Count() =>
    authors.Distinct()
      .Count();
}
