using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Boundaries that a class itself fills with arguments, if its project names the input and has no tests.</summary>
public sealed class ShapedBoundaries(INamedTypeSymbol symbol, Location place, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        (
            IsShaped()
                ? new ListedBoundaries(symbol, place, options)
                    .Where(boundary =>
                        boundary.TypeArguments
                            .Any(argument => argument.TypeKind != TypeKind.TypeParameter)
                        && !new IsInheritedInterface(symbol, boundary)
                            .Holds()
                    )
                : Enumerable.Empty<INamedTypeSymbol>()
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private bool IsShaped() =>
        symbol.TypeKind is TypeKind.Class or TypeKind.Struct
        && new ListedNames(options, place, "snippers.input_name")
            .Any()
        && !new IsTestProject(options)
            .Holds();
}
