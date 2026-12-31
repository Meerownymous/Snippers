using OneOf;

namespace Passes.SNIP1035_ForeignRecord;

public interface IUseCase<TWish, TOutcome> { TOutcome Outcome(TWish wish); }

public sealed record SoldOut(string Title);

public sealed class Ordering : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, SoldOut>>
{
    public sealed record Wish(string Title);

    public sealed record Placed(Placed.Line[] Lines)
    {
        public sealed record Line(string Title);
    }

    public OneOf<Placed, SoldOut> Outcome(Wish wish) => new SoldOut(wish.Title);
}
