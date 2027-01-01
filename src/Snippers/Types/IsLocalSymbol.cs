using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the symbol is declared inside a body, such as a local variable or the parameter of a lambda.</summary>
public sealed class IsLocalSymbol(ISymbol symbol) : FactEnvelope(() =>
    symbol is ILocalSymbol or IRangeVariableSymbol or ILabelSymbol
    || IsNestedFunction(symbol)
    || symbol is IParameterSymbol or ITypeParameterSymbol && IsNestedFunction(symbol.ContainingSymbol)
)
{
    private static bool IsNestedFunction(ISymbol symbol) =>
        symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction };
}
