namespace Passes.SNIP1008_EmptyObject;

public interface IOrderCount { int Count(Orders.Filter filter); }

public sealed class Orders : IOrderCount
{
    public int Count(Filter filter) => 0;

    // The .editorconfig of this file lists the name.
    public sealed record Filter;
}
