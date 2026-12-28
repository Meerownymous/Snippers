namespace Breaches.SNIP1029_FieldCount;

public interface IReport { int Size(); }

public sealed class DownloadReport : IReport
{
    private readonly int posts = 1;
    private readonly int images = 2;
    private readonly int videos = 3;
    private readonly int downloadMb = 4;
    private readonly int outputMb = 5;

    public int Size() => posts + images + videos + downloadMb + outputMb;
}
