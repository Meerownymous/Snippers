namespace Passes.SNIP1020_Envelope;

// The envelope comes from a package, so our code doesn't have to use it.
public sealed class HasStock : Facts.IFact
{
    public bool Holds() => true;
}

public interface IRefusal
{
    string Reason();
}

public abstract class RefusalEnvelope(System.Func<string> reason) : IRefusal
{
    public string Reason() => reason();
}

// A class with another base class can't derive from the envelope too.
public sealed class NoStockException : System.Exception, IRefusal
{
    public string Reason() => "No stock";
}
