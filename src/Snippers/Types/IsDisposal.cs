using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the interface is IDisposable or IAsyncDisposable, which a using calls.</summary>
public sealed class IsDisposal(INamedTypeSymbol contract) : FactEnvelope(() =>
    contract.ToDisplayString() is "System.IDisposable" or "System.IAsyncDisposable"
);
