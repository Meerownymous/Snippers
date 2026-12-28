using System.Linq;

namespace Strictify.Layout;

/// <summary>Whether the chain is broken, with a "." of it at the beginning of a line.</summary>
public sealed class AreBroken(ChainLinks links) : FactEnvelope(() =>
    links.Any(link =>
        new BeginsLine(link.Sign)
            .Holds()
    )
);
