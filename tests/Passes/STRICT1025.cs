namespace Passes.STRICT1025;

public interface ITitles { int Count(); }

public sealed class JoinedTitles(params System.Collections.Generic.IEnumerable<ITitles> all) : ITitles
{
    public int Count() => System.Linq.Enumerable.Sum(all, titles => titles.Count());
}

public static class TitleSmarts
{
    // The compiler gathers the values for a `params` collection by itself.
    public static ITitles Joined(this ITitles titles, ITitles others) => new JoinedTitles(titles, others);

    extension(ITitles titles)
    {
        public ITitles JoinedTwice => new JoinedTwice(titles);

        // An operator has no name that a class could share.
        public static ITitles operator +(ITitles left, ITitles right) => left.Joined(right);
    }
}

public sealed class JoinedTwice(ITitles titles) : ITitles
{
    public int Count() => titles.Count() * 2;
}
