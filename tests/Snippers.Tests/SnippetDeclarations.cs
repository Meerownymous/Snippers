using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests;

/// <summary>Everything a file declares outside of namespaces, as the compiler sees it.</summary>
public sealed class SnippetDeclarations(SyntaxTree file) : IEnumerable<INamedTypeSymbol>
{
    public SnippetDeclarations(string snippet) : this(
        CSharpSyntaxTree.ParseText(snippet)
    )
    { }

    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        CSharpCompilation.Create(
            "Snippet",
            [file],
            new PlatformReferences()
        ).Assembly
            .GlobalNamespace
            .GetTypeMembers()
            .AsEnumerable()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
