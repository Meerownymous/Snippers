namespace Passes.SNIP4001_InterfaceNoun;

// This interface comes from a package, and the .editorconfig lists it.
public sealed class IsPaid() : Facts.FactEnvelope(() => true);

public sealed class Lease : System.IDisposable
{
    public void Dispose() { }
}

// The base class from the package brings an interface that nobody here chose.
public sealed class PaymentOutcome(OneOf.OneOf<string, int> outcome) : OneOf.OneOfBase<string, int>(outcome);
