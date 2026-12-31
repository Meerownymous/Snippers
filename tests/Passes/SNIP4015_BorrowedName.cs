namespace Passes.SNIP4015_BorrowedName;

using System.Threading;

// .NET has an ITimer, and it doesn't count.
public sealed record Timer(int Seconds);
