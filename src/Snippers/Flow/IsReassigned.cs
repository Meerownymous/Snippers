using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the code assigns the variable of the name, or hands it over by reference.</summary>
public sealed class IsReassigned(IdentifierNameSyntax name, SyntaxNode code, SemanticModel model) : FactEnvelope(() =>
    code.DescendantNodes()
        .OfType<IdentifierNameSyntax>()
        .Where(other =>
            other.Identifier.ValueText == name.Identifier.ValueText &&
            SymbolEqualityComparer.Default.Equals(
                model.GetSymbolInfo(other)
                    .Symbol,
                model.GetSymbolInfo(name)
                    .Symbol
            )
        ).Any(IsTarget)
)
{
    private static bool IsTarget(IdentifierNameSyntax other) =>
        other.Ancestors()
            .TakeWhile(node => node is not StatementSyntax)
            .Any(node =>
                node switch
                {
                    AssignmentExpressionSyntax assignment => assignment.Left.Span.Contains(other.Span),
                    ArgumentSyntax argument => argument.Expression == other && !argument.RefKindKeyword.IsKind(SyntaxKind.None),
                    PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax or RefExpressionSyntax => new Assigns(node)
                        .Holds() || node is RefExpressionSyntax,
                    _ => false
                }
            );
}
