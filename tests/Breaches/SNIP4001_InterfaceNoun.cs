namespace Breaches.SNIP4001_InterfaceNoun;

public interface IOrders { int Count(); }

public sealed class Shelf : IOrders
{
    public int Count() => 0;
}
