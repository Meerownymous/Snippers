namespace Breaches.SNIP1037_SurplusNesting;

public interface IUseCase<TWish, TOutcome> { TOutcome Outcome(TWish wish); }

public sealed class Ordering : IUseCase<Ordering.Wish, int>
{
    public sealed record Wish(int Number);

    public sealed record SoldOut(int Number);

    public int Outcome(Wish wish) => wish.Number;
}
