using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether the class is abstract, implements the interface itself and is named after it.</summary>
public sealed class IsEnvelopeOf(INamedTypeSymbol symbol, INamedTypeSymbol contract) : FactEnvelope(() =>
    symbol.IsAbstract
    && $"I{symbol.Name}" == $"{contract.Name}Envelope"
    && new ImplementsByItself(symbol, contract)
        .Holds()
);
