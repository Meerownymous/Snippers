namespace Breaches.SNIP1035_ForeignRecord;

public interface IUseCase<TWish, TOutcome> { TOutcome Outcome(TWish wish); }

public sealed record Placed(int Number);

public sealed class Ordering : IUseCase<int, Placed>
{
    public Placed Outcome(int wish) => new(wish);
}
