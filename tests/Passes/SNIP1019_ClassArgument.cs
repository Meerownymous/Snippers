namespace Passes.SNIP1019_ClassArgument;

// The class of a package is no choice of this code.
public sealed class Facts
{
    public System.Collections.Generic.List<global::Facts.AlwaysTrue> All() => new();
}

public sealed record NoTerms<TQuery>;

// The class serves as a name alone.
public sealed class Queries
{
    public NoTerms<Facts> Terms() => new();
}
