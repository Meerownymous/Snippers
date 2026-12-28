using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class is abstract, implements the interface by itself and is named for it.</summary>
public sealed class IsEnvelopeOf(INamedTypeSymbol symbol, INamedTypeSymbol contract) : FactEnvelope(() =>
    symbol.IsAbstract
    && $"I{symbol.Name}" == $"{contract.Name}Envelope"
    && new ImplementsByItself(symbol, contract)
        .Holds()
);
