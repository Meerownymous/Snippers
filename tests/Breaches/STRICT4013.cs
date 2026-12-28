namespace Breaches.STRICT4013;

public interface IPosts { int Count(); }

public sealed class AsReport : IPosts
{
    public int Count() => 0;
}
