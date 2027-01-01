using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Full name of a symbol with its signature, where a number stands for each generic parameter.</summary>
public sealed class SymbolText(ISymbol symbol, SymbolDisplayMemberOptions place) : ScalarEnvelope<string>(() =>
    string.Concat(
        symbol.ToDisplayParts(
            new SymbolDisplayFormat(
                typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
                genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
                memberOptions: place | SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeType,
                extensionMethodStyle: SymbolDisplayExtensionMethodStyle.StaticMethod,
                parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeParamsRefOut,
                miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.ExpandValueTuple
            )
        ).Select(part =>
            part.Symbol is ITypeParameterSymbol parameter
                ? $"{parameter.TypeParameterKind}{parameter.Ordinal}"
                : part.Symbol is INamedTypeSymbol { IsFileLocal: true } hidden
                    ? $"{part} in {hidden.Locations[0].SourceTree?.FilePath}"
                    : $"{part}"
        )
    )
)
{
    /// <summary>Full name that begins with the class of the symbol.</summary>
    public SymbolText(ISymbol symbol) : this(symbol, SymbolDisplayMemberOptions.IncludeContainingType) { }
}
