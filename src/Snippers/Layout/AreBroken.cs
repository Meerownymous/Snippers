using System.Linq;

namespace Snippers.Layout;

/// <summary>Whether the chain is broken, which means that one of its "." begins a line.</summary>
public sealed class AreBroken(ChainLinks links) : FactEnvelope(() =>
    links.Any(link =>
        new BeginsLine(link.Sign)
            .Holds()
    )
);
