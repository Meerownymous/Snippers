using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Everything of your own projects that a storage keeps, without enums, each with the path to it.</summary>
public sealed class StoredSymbols(Compilation compilation, AnalyzerOptions options) : IEnumerable<(INamedTypeSymbol Symbol, string Path)>
{
    public IEnumerator<(INamedTypeSymbol Symbol, string Path)> GetEnumerator() =>
        new ReachedSymbols(
            compilation.SyntaxTrees
                .SelectMany(StoredArguments)
                .Concat(InnerSymbols()),
            KeptValues
        ).Where(stored => IsOwnShape(stored.Symbol))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ITypeSymbol> StoredArguments(SyntaxTree file) =>
        Listed(file, "snippers.storing_types")
            .SelectMany(storing =>
                file.GetRoot()
                    .DescendantNodes()
                    .OfType<GenericNameSyntax>()
                    .Where(name => name.Identifier.ValueText == storing)
            ).Select(name =>
                compilation.GetSemanticModel(file)
                    .GetSymbolInfo(name)
                    .Symbol
            ).OfType<INamedTypeSymbol>()
            .SelectMany(storing => storing.TypeArguments);

    private IEnumerable<ITypeSymbol> InnerSymbols()
    {
        var namespaces = compilation.SyntaxTrees
            .SelectMany(file => Listed(file, "snippers.inner_namespaces"))
            .Distinct()
            .ToArray();
        return new CodeSymbols(compilation, options)
            .Where(symbol =>
                new IsWithinNamespace(symbol, namespaces)
                    .Holds()
            ).SelectMany(WithNested);
    }

    private IEnumerable<string> Listed(SyntaxTree file, string key) =>
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GetOptions(file),
            key
        );

    private static IEnumerable<INamedTypeSymbol> WithNested(INamedTypeSymbol symbol) =>
        symbol.GetTypeMembers()
            .SelectMany(WithNested)
            .Prepend(symbol);

    private IEnumerable<(string Step, ITypeSymbol Next)> KeptValues(INamedTypeSymbol symbol) =>
        IsOwnShape(symbol)
            ? symbol.GetMembers()
                .Where(member =>
                    !member.IsStatic
                    && !new IsHidden(member)
                        .Holds()
                ).SelectMany(member =>
                    member switch
                    {
                        IFieldSymbol field => new[] { ($".{field.Name}", field.Type) },
                        IPropertySymbol property when IsKept(property) => new[] { ($".{property.Name}", property.Type) },
                        _ => Enumerable.Empty<(string, ITypeSymbol)>()
                    }
                ).Concat(
                    new[] { symbol.BaseType }
                        .OfType<ITypeSymbol>()
                        .Select(parent => (string.Empty, parent))
                )
            : Enumerable.Empty<(string, ITypeSymbol)>();

    private static bool IsKept(IPropertySymbol property) =>
        property.SetMethod is { }
        || property.ContainingType
            .GetMembers()
            .OfType<IFieldSymbol>()
            .Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

    private bool IsOwnShape(INamedTypeSymbol symbol) =>
        symbol.TypeKind != TypeKind.Enum
        && new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
            .Holds();
}
