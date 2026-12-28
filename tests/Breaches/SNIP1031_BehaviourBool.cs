namespace Breaches.SNIP1031_BehaviourBool;

public interface IExport { int Size(); }

public sealed class Export(bool zipped) : IExport
{
    public int Size() => zipped ? 1 : 2;
}
