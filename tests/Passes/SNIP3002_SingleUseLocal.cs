using System;
using System.Diagnostics;

namespace Passes.SNIP3002_SingleUseLocal;

public sealed class Measured(Func<int> count)
{
    // The stopwatch starts before the count, and we read the time after it.
    public (int Count, TimeSpan Time) Result()
    {
        var watch = Stopwatch.StartNew();
        return (count(), watch.Elapsed);
    }
}
