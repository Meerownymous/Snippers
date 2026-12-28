using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether the class declares a test.</summary>
public sealed class HoldsTests(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.GetMembers()
        .Any(member =>
            new IsTest(member)
                .Holds()
        )
);
