using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Snippers.Types;

namespace Snippers.Layout;

/// <summary>Rule that reports an extension method if its file doesn't declare the class it makes.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SmartPlaceRule() : RuleEnvelope(
    "SNIP2009_SmartPlace",
    "An extension method stands in the file of the class it makes",
    "'{0}' makes a '{1}'. {2}.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(started =>
    {
        var smarts = new ConcurrentBag<(IMethodSymbol Smart, INamedTypeSymbol Owner, INamedTypeSymbol Made)>();
        started.RegisterOperationBlockAction(blocks =>
        {
            foreach (var smart in Smarts(blocks))
                smarts.Add(smart);
        });
        started.RegisterCompilationEndAction(ended => Report(ended, smarts, descriptor));
    })
)
{
    private static IEnumerable<(IMethodSymbol, INamedTypeSymbol, INamedTypeSymbol)> Smarts(OperationBlockAnalysisContext context) =>
        new[] { context.OwningSymbol }
            .OfType<IMethodSymbol>()
            .Where(IsExtension)
            .SelectMany(smart =>
                context.OperationBlocks
                    .OfType<IBlockOperation>()
                    .SelectMany(body =>
                        new MadeClass(
                            body,
                            Name(smart)
                        )
                    )
                    .Select(made => (smart, Holder(smart.ContainingType), made))
            );

    private static bool IsExtension(IMethodSymbol method) =>
        method.IsExtensionMethod ||
        method.ContainingType is { } owner &&
        new IsExtensionBlock(owner)
            .Holds();

    private static INamedTypeSymbol Holder(INamedTypeSymbol symbol) =>
        symbol.ContainingType is { } surrounding &&
        new IsExtensionBlock(symbol)
            .Holds()
                ? surrounding
                : symbol;

    private static void Report(
        CompilationAnalysisContext context,
        IEnumerable<(IMethodSymbol Smart, INamedTypeSymbol Owner, INamedTypeSymbol Made)> smarts,
        DiagnosticDescriptor descriptor
    )
    {
        foreach (var overloads in
            smarts.Where(smart => MayStandTogether(smart.Owner, smart.Made, context.Options))
                .GroupBy(smart => (smart.Owner.ToDisplayString(), Name(smart.Smart), smart.Made.ToDisplayString()))
        )
        {
            var (first, owner, made) = overloads.OrderBy(smart => Place(smart.Smart), StringComparer.Ordinal)
                .First();
            var isHome = overloads.Any(smart => SharesFile(smart.Smart, made));
            if (!isHome || !IsPartial(owner))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(first, context.Options)
                            .Value(),
                        Name(first),
                        made.Name,
                        isHome
                            ? $"Make '{owner.Name}' partial, so the file of each other class can add to it"
                            : $"Move it into the file of that class, into a partial class '{owner.Name}'"
                    )
                );
        }
    }

    private static bool MayStandTogether(INamedTypeSymbol owner, INamedTypeSymbol made, AnalyzerOptions options) =>
        SymbolEqualityComparer.Default.Equals(owner.ContainingNamespace, made.ContainingNamespace)
        && !IsNestedIn(made, owner)
        && made.Locations
            .Any(location =>
                location.SourceTree is { } file
                && !new IsGenerated(file, options)
                    .Holds()
            );

    private static bool IsNestedIn(INamedTypeSymbol made, INamedTypeSymbol owner) =>
        made.ContainingType is { } surrounding &&
        (SymbolEqualityComparer.Default.Equals(surrounding, owner) || IsNestedIn(surrounding, owner));

    private static string Name(ISymbol smart) =>
        new AuthoredName(smart)
            .Value();

    private static bool SharesFile(ISymbol smart, INamedTypeSymbol made) =>
        smart.Locations
            .Any(place => made.Locations.Any(location => location.SourceTree == place.SourceTree));

    private static string Place(ISymbol smart) =>
        $"{smart.Locations[0].SourceTree?.FilePath}:{smart.Locations[0].SourceSpan.Start:D9}";

    private static bool IsPartial(INamedTypeSymbol symbol) =>
        symbol.DeclaringSyntaxReferences
            .Select(part => part.GetSyntax())
            .OfType<TypeDeclarationSyntax>()
            .Any(part => part.Modifiers.Any(SyntaxKind.PartialKeyword));
}
