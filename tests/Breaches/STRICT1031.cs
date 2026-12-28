namespace Breaches.STRICT1031;

public interface IExport { int Size(); }

public sealed class Export(bool zipped) : IExport
{
    public int Size() => zipped ? 1 : 2;
}
