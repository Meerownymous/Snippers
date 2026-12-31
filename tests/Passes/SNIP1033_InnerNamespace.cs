namespace Passes.SNIP1033_InnerNamespace
{
    // The package's namespace isn't listed, and the listed one belongs to this project.
    public sealed class Page
    {
        public Facts.AlwaysTrue Fact() => throw new System.NotSupportedException();

        public Entities.Total Total() => new(1);
    }
}

namespace Passes.SNIP1033_InnerNamespace.Entities
{
    public sealed record Total(int Value);
}
