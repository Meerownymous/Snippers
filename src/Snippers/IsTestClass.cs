using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether xunit finds tests in the class, including inherited ones and those in nested classes.</summary>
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
