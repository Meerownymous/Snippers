namespace Breaches.SNIP1036_ScatteredPart;

public interface IUseCase<TWish, TOutcome> { TOutcome Outcome(TWish wish); }

public sealed record Address(string City);

public sealed class Ordering : IUseCase<Ordering.Wish, string>
{
    public sealed record Wish(Address Home);

    public string Outcome(Wish wish) => wish.Home.City;
}
