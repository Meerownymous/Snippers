namespace Passes.SNIP1002_InterfaceCount;

public interface IName { string Name(); }

// The interface of a base class from a package is no choice of this class.
public sealed class Signature() : Facts.FactEnvelope(() => true), IName
{
    public string Name() => "Ada";
}
