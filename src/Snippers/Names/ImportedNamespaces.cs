using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Names;

/// <summary>Namespaces that a using directive of the project names, except those of .NET and xunit.</summary>
public sealed class ImportedNamespaces(Compilation compilation) : IEnumerable<INamespaceSymbol>
{
    public IEnumerator<INamespaceSymbol> GetEnumerator() =>
        compilation.SyntaxTrees
            .SelectMany(file =>
                file.GetRoot()
                    .DescendantNodes(node => node is CompilationUnitSyntax or BaseNamespaceDeclarationSyntax)
            ).OfType<UsingDirectiveSyntax>()
            .Where(directive => directive.Alias is not { })
            .Select(directive =>
                compilation.GetSemanticModel(directive.SyntaxTree)
                    .GetSymbolInfo(directive.NamespaceOrType)
                    .Symbol
            ).OfType<INamespaceSymbol>()
            .Distinct<INamespaceSymbol>(SymbolEqualityComparer.Default)
            .Where(space =>
                space.ToDisplayString()
                    .Split('.')[0] is not ("System" or "Microsoft" or "Xunit")
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
