using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether it is a record of the project with values, and no generic container.</summary>
public sealed class IsDataRecord(INamedTypeSymbol symbol, IAssemblySymbol project) : FactEnvelope(() =>
    symbol is { IsRecord: true, Arity: 0 }
    && SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, project)
    && new Lineage(symbol)
        .SelectMany(ancestor => new HandedOutValues(ancestor))
        .Any()
);
