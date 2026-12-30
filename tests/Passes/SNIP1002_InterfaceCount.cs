namespace Passes.SNIP1002_InterfaceCount;

public interface IName { string Name(); }

// The interface comes from the base class of a package, so this class didn't choose it.
public sealed class Signature() : Facts.FactEnvelope(() => true), IName
{
    public string Name() => "Ada";
}
