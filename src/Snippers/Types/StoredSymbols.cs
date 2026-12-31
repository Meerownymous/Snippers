using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Everything of your own projects that a storage keeps, without enums and generic containers, each with the path to it.</summary>
public sealed class StoredSymbols(
    Compilation compilation,
    IReadOnlyCollection<INamedTypeSymbol> declared,
    AnalyzerOptions options,
    CancellationToken token
) : IEnumerable<(INamedTypeSymbol Symbol, string Path)>
{
    public IEnumerator<(INamedTypeSymbol Symbol, string Path)> GetEnumerator() =>
        new ReachedSymbols(
            StoredArguments()
                .Concat(SymbolsOfNamespaces()),
            KeptValues,
            token
        ).Where(stored => IsOwnShape(stored.Symbol) && (!stored.Symbol.IsGenericType || stored.Path == stored.Symbol.Name))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ITypeSymbol> StoredArguments()
    {
        var storing = new HashSet<string>(
            Listed("snippers.storing_types")
        );
        var names = new HashSet<string>(
            storing.Concat(
                Declarers(storing)
                    .SelectMany(declarer => StoringNames(declarer, storing))
            )
        );
        return names.Count == 0
            ? Enumerable.Empty<ITypeSymbol>()
            : compilation.SyntaxTrees
                .SelectMany(file => WrittenSymbols(file, names))
                .SelectMany(written => new NamedParts(written))
                .SelectMany(part => new Lineage(part))
                .Where(part => storing.Contains(part.Name))
                .SelectMany(part => part.TypeArguments);
    }

    private IEnumerable<INamedTypeSymbol> Declarers(HashSet<string> storing) =>
        storing.Count == 0
            ? Enumerable.Empty<INamedTypeSymbol>()
            : compilation.SourceModule
                .ReferencedAssemblySymbols
                .Where(assembly =>
                    assembly.TypeNames
                        .Select(name => name.Split('`')[0])
                        .Any(storing.Contains)
                ).SelectMany(assembly => new DeclaredSymbols(assembly.GlobalNamespace))
                .Concat(declared);

    private static IEnumerable<string> StoringNames(INamedTypeSymbol declarer, HashSet<string> storing) =>
        declarer.GetMembers()
            .OfType<IMethodSymbol>()
            .Where(method =>
                new NamedParts(method.ReturnType)
                    .Any(part => storing.Contains(part.Name))
            ).Select(method => method.Name)
            .Concat(
                new Lineage(declarer)
                    .Where(ancestor => storing.Contains(ancestor.Name))
                    .Select(_ => declarer.Name)
            );

    private IEnumerable<ITypeSymbol> WrittenSymbols(SyntaxTree file, HashSet<string> names)
    {
        var model = compilation.GetSemanticModel(file);
        return file.GetRoot(token)
            .DescendantNodes()
            .OfType<SimpleNameSyntax>()
            .Where(name => names.Contains(name.Identifier.ValueText))
            .Select(name => model.GetSymbolInfo(name, token).Symbol)
            .SelectMany(symbol =>
                symbol switch
                {
                    INamedTypeSymbol named => new ITypeSymbol[] { named },
                    IMethodSymbol method => new[] { method.ReturnType },
                    _ => Enumerable.Empty<ITypeSymbol>()
                }
            );
    }

    private IEnumerable<ITypeSymbol> SymbolsOfNamespaces()
    {
        var namespaces = Listed("snippers.inner_namespaces")
            .Concat(
                Listed("snippers.stored_namespaces")
            ).ToArray();
        return declared.Where(symbol =>
            new IsWithinNamespace(symbol, namespaces)
                .Holds()
        );
    }

    private IEnumerable<string> Listed(string key) =>
        compilation.SyntaxTrees
            .SelectMany(file =>
                new ListedNames(
                    options.AnalyzerConfigOptionsProvider.GetOptions(file),
                    key
                )
            ).Distinct();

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
                        .Select(parent => (string.Empty, symbol.IsRecord ? parent : parent.OriginalDefinition))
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
