namespace Breaches.SNIP2007_NeedlessBreak;

public sealed class Report(string author)
{
    public override string ToString() =>
        string.Concat(
            author.PadLeft(20)
        );
}
