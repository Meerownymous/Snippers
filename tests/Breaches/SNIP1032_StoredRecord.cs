namespace Breaches.SNIP1032_StoredRecord;

public interface IUseCase<TWish, TOutcome> { System.Threading.Tasks.Task<TOutcome> Outcome(TWish wish); }

public sealed class EntityBlueprint<T>(System.Func<T, System.Guid> id)
{
    public System.Guid Id(T entity) => id(entity);
}

public sealed record Order(System.Guid Id, string CardNumber);

public sealed class OrderBlueprints
{
    public EntityBlueprint<Order> Orders() => new(order => order.Id);
}

public sealed class AllOrders : IUseCase<int, Order[]>
{
    public System.Threading.Tasks.Task<Order[]> Outcome(int wish) =>
        System.Threading.Tasks.Task.FromResult(new Order[wish]);
}
