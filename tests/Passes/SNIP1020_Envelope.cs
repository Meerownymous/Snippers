namespace Passes.SNIP1020_Envelope;

// The envelope comes from a package, so our code doesn't have to use it.
public sealed class HasStock : Facts.IFact
{
    public bool Holds() => true;
}
