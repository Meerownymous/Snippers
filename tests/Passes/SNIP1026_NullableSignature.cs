#nullable enable
using System.Collections.Generic;

namespace Passes.SNIP1026_NullableSignature;

public sealed class TitleOrder : IComparer<string>
{
    // The signature comes from an interface in the SDK.
    public int Compare(string? x, string? y) => string.CompareOrdinal(x, y);
}

// A value of a record may be missing.
public sealed record Booking(string Title, string? Note);
