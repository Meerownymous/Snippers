using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Bare;

/// <summary>Rule that reports each interface.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceRule() : RuleEnvelope(
    "BARE1_Interface",
    "No interface",
    "'{0}' is an interface",
    DiagnosticSeverity.Error,
    new NodeInspection<InterfaceDeclarationSyntax>(
        (context, node, descriptor) =>
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, node.Identifier.GetLocation(), node.Identifier.Text)
            ),
        SyntaxKind.InterfaceDeclaration
    )
);
