using System;
using System.Threading.Tasks;
using OneOf;

namespace Passes.SNIP1032_StoredRecord;

public interface IUseCase<TWish, TOutcome> { Task<TOutcome> Outcome(TWish wish); }

public sealed class EntityBlueprint<T>(Func<T, Guid> id)
{
    public Guid Id(T entity) => id(entity);
}

public enum Mood { Glad }

public sealed record Order(Guid Id, string Title, Mood Mood, string CardNumber);

public sealed class OrderBlueprints
{
    public EntityBlueprint<Order> Orders() => new(order => order.Id);
}

// The outcome has its own records and shares only an enum with the storage.
public sealed record OrderLine(string Title, Mood Mood);

public sealed record Refusal(string Reason);

public sealed class AllOrders : IUseCase<Mood, OneOf<OrderLine[], Refusal>>
{
    public Task<OneOf<OrderLine[], Refusal>> Outcome(Mood wish) =>
        Task.FromResult<OneOf<OrderLine[], Refusal>>(new Refusal($"{wish}"));
}
