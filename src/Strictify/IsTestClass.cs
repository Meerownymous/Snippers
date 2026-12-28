using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether xunit finds tests in the class: its own, inherited ones, or those of a class nested in it.</summary>
public sealed class IsTestClass(INamedTypeSymbol symbol) : FactEnvelope(() =>
    new Lineage(symbol)
        .Any(ancestor =>
            new HoldsTests(ancestor)
                .Holds()
        )
    || symbol.GetTypeMembers()
        .Any(nested =>
            new IsTestClass(nested)
                .Holds()
        )
);
