using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Types;

/// <summary>Tokens of a method's body, the same for an expression and for a block that returns it.</summary>
public sealed class BodyTokens(MethodDeclarationSyntax method) : IEnumerable<SyntaxToken>
{
    public IEnumerator<SyntaxToken> GetEnumerator() =>
        InnerTokens(method)
            .SkipWhile(token => token.IsKind(SyntaxKind.ReturnKeyword))
            .Reverse()
            .SkipWhile(token => token.IsKind(SyntaxKind.SemicolonToken))
            .Reverse()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<SyntaxToken> InnerTokens(MethodDeclarationSyntax method) =>
        method switch
        {
            { ExpressionBody: { } arrow } => arrow.Expression.DescendantTokens(),
            { Body: { } block } => block.Statements.SelectMany(statement => statement.DescendantTokens()),
            _ => []
        };
}
