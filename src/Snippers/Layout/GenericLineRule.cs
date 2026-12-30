using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Layout;

/// <summary>Rule that reports a name between angle brackets that shares its line, if the brackets span several lines.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class GenericLineRule() : RuleEnvelope(
    "SNIP2008_GenericLine",
    "Angle brackets that span lines hold one name on each",
    "These angle brackets span lines. Begin a new line with '{0}', or write all of them on one line.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var name in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .SelectMany(NamesSharingLine)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    name.GetLocation(),
                    name.ToString()
                )
            );
    }

    private static IEnumerable<SyntaxNode> NamesSharingLine(SyntaxNode node) =>
        node switch
        {
            TypeArgumentListSyntax list => NamesSharingLine(list.Arguments),
            TypeParameterListSyntax list => NamesSharingLine(list.Parameters),
            _ => []
        };

    private static IEnumerable<SyntaxNode> NamesSharingLine(IReadOnlyList<SyntaxNode> names) =>
        names.Count > 1 && names.Any(BeginsLine)
            ? names.Where(name => !BeginsLine(name))
            : [];

    private static bool BeginsLine(SyntaxNode name) =>
        new BeginsLine(name.GetFirstToken())
            .Holds();
}
