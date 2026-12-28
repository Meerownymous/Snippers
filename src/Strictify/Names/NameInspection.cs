using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>An inspection of each name that its declaration chose, which reports every fault found in it.</summary>
public sealed class NameInspection(Func<ISymbol, IEnumerable<object[]>> nameAsFaults) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterSyntaxNodeAction(
            declaration => Report(declaration, nameAsFaults, finding),
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration,
            SyntaxKind.InterfaceDeclaration,
            SyntaxKind.EnumDeclaration,
            SyntaxKind.EnumMemberDeclaration,
            SyntaxKind.DelegateDeclaration,
            SyntaxKind.MethodDeclaration,
            SyntaxKind.LocalFunctionStatement,
            SyntaxKind.PropertyDeclaration,
            SyntaxKind.EventDeclaration,
            SyntaxKind.VariableDeclarator,
            SyntaxKind.SingleVariableDesignation,
            SyntaxKind.ForEachStatement,
            SyntaxKind.Parameter,
            SyntaxKind.TypeParameter
        );

    private static void Report(
        SyntaxNodeAnalysisContext context,
        Func<ISymbol, IEnumerable<object[]>> nameAsFaults,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) is { } symbol
            && IsFirstAuthored(symbol, context.Node.GetLocation(), context.Options)
            && !new IsImposed(symbol)
                .Holds()
        )
            foreach (var fault in nameAsFaults(symbol))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(symbol, context.Options)
                            .Value(),
                        fault
                    )
                );
    }

    /// <summary>Whether the declaration holds the first authored place of its symbol.</summary>
    private static bool IsFirstAuthored(ISymbol symbol, Location declaration, AnalyzerOptions options) =>
        new AuthoredLocation(symbol, options)
            .Value() is var first
        && declaration.SourceTree == first.SourceTree
        && declaration.SourceSpan.Contains(first.SourceSpan);
}
