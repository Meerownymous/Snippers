using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace Snippers.Names;

/// <summary>Name of the symbol, without the leading I if it is an interface.</summary>
public sealed class BareName(ITypeSymbol symbol) : ScalarEnvelope<string>(() =>
    symbol.TypeKind == TypeKind.Interface && Regex.IsMatch(symbol.Name, @"^I\p{Lu}")
        ? symbol.Name.Substring(1)
        : symbol.Name
);
