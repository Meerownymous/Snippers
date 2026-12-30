using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the program starts in this class.</summary>
public sealed class HoldsEntryPoint(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.GetMembers()
        .Any(member =>
            new IsEntryPoint(member)
                .Holds()
        )
);
