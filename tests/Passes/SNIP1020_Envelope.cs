namespace Passes.SNIP1020_Envelope;

// The envelope of a package belongs to the package.
public sealed class HasStock : Facts.IFact
{
    public bool Holds() => true;
}
