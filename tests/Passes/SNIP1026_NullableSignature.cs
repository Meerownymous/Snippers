#nullable enable
using System.Collections.Generic;

namespace Passes.SNIP1026_NullableSignature;

public sealed class TitleOrder : IComparer<string>
{
    // The interface of the SDK gives the signature.
    public int Compare(string? x, string? y) => string.CompareOrdinal(x, y);
}

// A value of a record may be missing.
public sealed record Booking(string Title, string? Note);
