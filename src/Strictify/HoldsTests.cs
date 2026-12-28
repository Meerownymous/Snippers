using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class declares a test.</summary>
public sealed class HoldsTests(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.GetMembers()
        .Any(member =>
            new IsTest(member)
                .Holds()
        )
);
