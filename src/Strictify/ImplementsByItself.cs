using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class itself declares the interface, whatever its generic arguments.</summary>
public sealed class ImplementsByItself(INamedTypeSymbol symbol, INamedTypeSymbol contract) : FactEnvelope(() =>
    symbol.Interfaces
        .Any(implemented => SymbolEqualityComparer.Default.Equals(implemented.OriginalDefinition, contract.OriginalDefinition))
);
