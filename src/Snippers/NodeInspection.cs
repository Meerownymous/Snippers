using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers;

/// <summary>An inspection of each node of the given kinds.</summary>
public sealed class NodeInspection<TNode>(Action<SyntaxNodeAnalysisContext, TNode, DiagnosticDescriptor> report, params SyntaxKind[] kinds) : IInspection
    where TNode : SyntaxNode
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterSyntaxNodeAction(
            // Roslyn hands over each node as its base class, and the kind tells its class.
#pragma warning disable SNIP1021_Cast
            context => report(context, (TNode)context.Node, finding),
#pragma warning restore SNIP1021_Cast
            kinds
        );
}
