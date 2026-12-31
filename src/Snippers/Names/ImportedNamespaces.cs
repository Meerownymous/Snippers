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
            .Select(file => file.GetRoot())
            .OfType<CompilationUnitSyntax>()
            .SelectMany(file => file.Usings)
            .Where(directive => directive.StaticKeyword.IsKind(SyntaxKind.None) && directive.Alias is not { })
            .Select(directive =>
                $"{directive.Name}"
                    .Split(':')
                    .Last()
            ).Distinct()
            .Where(name => name.Split('.')[0] is not ("System" or "Microsoft" or "Xunit"))
            .SelectMany(name => new NamedNamespaces(compilation.GlobalNamespace, name))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
