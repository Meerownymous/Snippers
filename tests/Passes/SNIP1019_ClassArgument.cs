namespace Passes.SNIP1019_ClassArgument;

// The class comes from a package, so this code didn't choose it.
public sealed class Facts
{
    public System.Collections.Generic.List<global::Facts.AlwaysTrue> All() => new();
}

public sealed record NoTerms<TQuery>;

// The class is only used as a name.
public sealed class Queries
{
    public NoTerms<Facts> Terms() => new();
}
