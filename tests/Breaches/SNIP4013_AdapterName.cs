namespace Breaches.SNIP4013_AdapterName;

public interface IPosts { int Count(); }

public sealed class AsReport : IPosts
{
    public int Count() => 0;
}
