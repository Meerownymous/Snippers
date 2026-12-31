using System.Threading;

namespace Passes.SNIP4015_BorrowedName;

// .NET has an ITimer, and it doesn't count.
public sealed record Timer(int Seconds);
