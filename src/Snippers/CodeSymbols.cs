using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers;

/// <summary>Everything that your own projects declare, without packages, the SDK and nested declarations.</summary>
public sealed class CodeSymbols(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        compilation.SourceModule
            .ReferencedAssemblySymbols
            .Append(compilation.Assembly)
            .Where(assembly =>
                new IsOfTheCode(assembly, compilation, options)
                    .Holds()
            ).SelectMany(assembly => Declared(assembly.GlobalNamespace))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<INamedTypeSymbol> Declared(INamespaceSymbol space) =>
        space.GetTypeMembers()
            .Concat(
                space.GetNamespaceMembers()
                    .SelectMany(Declared)
            );
}
