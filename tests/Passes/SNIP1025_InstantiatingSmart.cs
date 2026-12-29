namespace Passes.SNIP1025_InstantiatingSmart;

public interface ITitles { int Count(); ITitles With(ITitles others); }

public sealed class JoinedTitles(params System.Collections.Generic.IEnumerable<ITitles> all) : ITitles
{
    public int Count() => System.Linq.Enumerable.Sum(all, titles => titles.Count());

    public ITitles With(ITitles others) => new JoinedTitles(this, others);
}

public static class TitleSmarts
{
    // The joined titles stay joined titles, with one more part.
    public static JoinedTitles And(this JoinedTitles titles, ITitles others) =>
        new JoinedTitles(titles, new JoinedTwice(others));

    // The compiler gathers the values for a `params` collection by itself.
    public static ITitles Joined(this ITitles titles, ITitles others) => new JoinedTitles(titles, others);

    // A tuple holds its elements side by side.
    public static ITitles Joined(this (ITitles first, ITitles second) titles) =>
        new JoinedTitles(titles.first, titles.second);

    extension(ITitles titles)
    {
        public ITitles JoinedTwice => new JoinedTwice(titles);

        // The object that the block extends takes in the new one.
        public ITitles Joined(ITitles first, ITitles second) => titles.With(new JoinedTitles(first, second));

        // An operator has no name that a class could share.
        public static ITitles operator +(ITitles left, ITitles right) => left.Joined(right);
    }
}

public sealed class JoinedTwice(ITitles titles) : ITitles
{
    public int Count() => titles.Count() * 2;

    public ITitles With(ITitles others) => new JoinedTitles(this, others);
}
