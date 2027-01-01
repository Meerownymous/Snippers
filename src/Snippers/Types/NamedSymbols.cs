using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Types;

/// <summary>Names in a piece of code, each with the symbol that it stands for.</summary>
public sealed class NamedSymbols(IEnumerable<SyntaxToken> code, SemanticModel model) : IEnumerable<KeyValuePair<SyntaxToken, ISymbol>>
{
    public IEnumerator<KeyValuePair<SyntaxToken, ISymbol>> GetEnumerator()
    {
        foreach (var name in code.Where(token => token.IsKind(SyntaxKind.IdentifierToken)))
            if (name.Parent is SimpleNameSyntax use && model.GetSymbolInfo(use).Symbol is { } used)
                yield return new(name, used);
            else if (name.Parent is { } declaration && model.GetDeclaredSymbol(declaration) is { } declared)
                yield return new(name, declared);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
