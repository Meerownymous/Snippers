using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>Rule that reports a doc comment on a private method, a field or any other member whose name should explain it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CommentPlaceRule() : RuleEnvelope(
    "SNIP4011_CommentPlace",
    "A doc comment stands where a caller reads it",
    "This member carries a doc comment. Say it in the name. A comment stands at a type, an interface member, an extension method or a further constructor.",
    DiagnosticSeverity.Error,
    new CommentInspection((_, documentedToken, _) =>
        IsOfMember(documentedToken) &&
        !new HasCommentPlace(documentedToken)
            .Holds()
                ? new[] { new object[0] }
                : Enumerable.Empty<object[]>()
    )
)
{
    private static bool IsOfMember(SyntaxToken token) =>
        token.Parent is { } node &&
        node.AncestorsAndSelf()
            .OfType<TypeDeclarationSyntax>()
            .Any();
}
