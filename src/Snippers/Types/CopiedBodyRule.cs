using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Rule that reports a method whose body also stands in another class of the project.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CopiedBodyRule() : RuleEnvelope(
    "SNIP1040_CopiedBody",
    "Two classes share a method instead of copying its body",
    "'{0}' has the same body as '{1}'. Move the body into a class of its own that both classes take.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        {
            var outlineByMethod = new ConcurrentDictionary<IMethodSymbol, string>(SymbolEqualityComparer.Default);
            start.RegisterSyntaxNodeAction(
                node => NoteOutline(node, outlineByMethod),
                SyntaxKind.MethodDeclaration
            );
            start.RegisterCompilationEndAction(end => Report(end, outlineByMethod, descriptor));
        }
    ),
    WellKnownDiagnosticTags.CompilationEnd
)
{
    private const int SHORTEST_COPY_TOKENS = 30;

    private static void NoteOutline(SyntaxNodeAnalysisContext context, ConcurrentDictionary<IMethodSymbol, string> outlineByMethod)
    {
        if (context is { Node: MethodDeclarationSyntax declaration, ContainingSymbol: IMethodSymbol method } && !IsTest(method))
        {
            var tokens = new BodyTokens(declaration)
                .ToArray();
            if (tokens.Length >= SHORTEST_COPY_TOKENS)
                outlineByMethod.TryAdd(
                    method,
                    Outline(tokens)
                );
        }
    }

    private static bool IsTest(IMethodSymbol method) =>
        new IsTest(method)
            .Holds();

    private static string Outline(IEnumerable<SyntaxToken> tokens) =>
        string.Join(
            " ",
            tokens.Select(token =>
                token.IsKind(SyntaxKind.IdentifierToken)
                    ? "name"
                    : new TokenText(token)
                        .Value()
            )
        );

    private static void Report(
        CompilationAnalysisContext context, ConcurrentDictionary<IMethodSymbol, string> outlineByMethod, DiagnosticDescriptor descriptor
    )
    {
        foreach (var copies in Copies(outlineByMethod, context.Compilation))
            foreach (var copy in copies)
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(copy, context.Options)
                            .Value(),
                        copy.Name,
                        copies.First(other => !IsSameClass(other, copy))
                            .ToDisplayString()
                    )
                );
    }

    private static IEnumerable<IMethodSymbol[]> Copies(ConcurrentDictionary<IMethodSymbol, string> outlineByMethod, Compilation compilation) =>
        outlineByMethod
            .GroupBy(noted => noted.Value, noted => noted.Key)
            .Where(AreInSeveralClasses)
            .SelectMany(alike => alike.GroupBy(method => Shape(method, compilation)))
            .Where(AreInSeveralClasses)
            .Select(copies =>
                copies.OrderBy(copy => copy.Locations[0].SourceTree?.FilePath, StringComparer.Ordinal)
                    .ThenBy(copy => copy.Locations[0].SourceSpan.Start)
                    .ToArray()
            );

    private static bool AreInSeveralClasses(IEnumerable<IMethodSymbol> methods) =>
        methods.Any(method => !IsSameClass(method, methods.First()));

    private static bool IsSameClass(IMethodSymbol method, IMethodSymbol other) =>
        SymbolEqualityComparer.Default.Equals(method.ContainingType, other.ContainingType);

    private static string Shape(IMethodSymbol copy, Compilation compilation) =>
        string.Concat(
            copy.DeclaringSyntaxReferences
                .Select(reference => reference.GetSyntax())
                .OfType<MethodDeclarationSyntax>()
                .Select(declaration =>
                    new BodyShape(copy, declaration, compilation)
                        .Value()
                )
        );
}
