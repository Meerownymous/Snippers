namespace Breaches.SNIP1011_RecordValues;

public interface IAuthor { string Name(); }

public sealed record Draft(string Title, IAuthor Author);
