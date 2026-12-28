using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>Whether an exception is asked for its class, or a value of a third-party API for one of that kind.</summary>
public sealed class IsForeignQuestion(ITypeSymbol declared, ITypeSymbol asked, Compilation compilation, AnalyzerOptions options)
    : FactEnvelope(() =>
        declared is INamedTypeSymbol given &&
        asked is INamedTypeSymbol wanted &&
        (IsException(given) || TellsApartByClass(given) && !IsOwn(given, compilation, options) && !IsOwn(wanted, compilation, options))
    )
{
    private static bool IsOwn(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
            .Holds();

    private static bool IsException(INamedTypeSymbol symbol) =>
        new Lineage(symbol)
            .Any(ancestor => ancestor.ToDisplayString() == "System.Exception");

    /// <summary>Whether the API has no other way to tell its objects apart.</summary>
    private static bool TellsApartByClass(INamedTypeSymbol symbol) => IsExpression(symbol) || !IsOfDotNet(symbol);

    private static bool IsExpression(INamedTypeSymbol symbol) =>
        symbol.ContainingNamespace.ToDisplayString() == "System.Linq.Expressions";

    private static bool IsOfDotNet(INamedTypeSymbol symbol) =>
        new IsDotNetSigned(symbol.ContainingAssembly)
            .Holds();
}
