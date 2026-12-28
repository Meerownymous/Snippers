using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Flow;

/// <summary>Whether the node reads an element, or a property or field that could change.</summary>
public sealed class ReadsState(SyntaxNode node, SemanticModel model) : FactEnvelope(() =>
    node.Evaluated()
        .Any(part =>
            part is ElementAccessExpressionSyntax ||
            part is SimpleNameSyntax && CouldChange(part, model)
        )
)
{
    private static bool CouldChange(SyntaxNode name, SemanticModel model) =>
        model.GetSymbolInfo(name).Symbol switch
        {
            IFieldSymbol field => !field.IsConst && !field.IsReadOnly,
            IPropertySymbol property => !new IsImmutable(property)
                .Holds(),
            _ => false
        };
}
