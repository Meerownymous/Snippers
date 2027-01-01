using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Whether the expression converts an object by an operator that its own class declares in the code.</summary>
public sealed class ConvertsItself(IOperation expression, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    expression is IConversionOperation { OperatorMethod: { Parameters: { Length: 1 } converted, ContainingType: { } owner } } &&
    SymbolEqualityComparer.Default.Equals(owner, converted[0].Type) &&
    new IsOfTheCode(owner.ContainingAssembly, compilation, options)
        .Holds()
);
