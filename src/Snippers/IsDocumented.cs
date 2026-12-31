using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers;

/// <summary>Whether the symbol has any kind of doc comment, including an inheritdoc.</summary>
public sealed class IsDocumented(ISymbol symbol) : FactEnvelope(() =>
    symbol.DeclaringSyntaxReferences
        .SelectMany(part =>
            part.GetSyntax()
                .AncestorsAndSelf()
                .OfType<MemberDeclarationSyntax>()
                .Take(1)
        ).SelectMany(declaration => declaration.GetLeadingTrivia())
        .Any(trivia =>
            new IsDocComment(trivia)
                .Holds()
        )
);
