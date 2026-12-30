using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether the class itself declares the interface, no matter with which generic arguments.</summary>
public sealed class ImplementsByItself(INamedTypeSymbol symbol, INamedTypeSymbol contract) : FactEnvelope(() =>
    symbol.Interfaces
        .Any(implemented => SymbolEqualityComparer.Default.Equals(implemented.OriginalDefinition, contract.OriginalDefinition))
);
