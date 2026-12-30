using System;

namespace Facts;

/// <summary>Interface that a package provides together with its envelope.</summary>
public interface IFact
{
    /// <summary>Whether the fact is true.</summary>
    bool Holds();
}

/// <summary>Envelope that the package provides for its interface.</summary>
public abstract class FactEnvelope(Func<bool> holds) : IFact
{
    public bool Holds() => holds();
}

/// <summary>Class that the package provides.</summary>
public sealed class AlwaysTrue() : FactEnvelope(() => true);
