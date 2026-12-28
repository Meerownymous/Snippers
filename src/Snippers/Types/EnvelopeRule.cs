using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a class that implements an interface by itself although the code holds an envelope for it.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EnvelopeRule() : RuleEnvelope(
    "SNIP1020_Envelope",
    "A class wears the envelope of its interface",
    "'{0}' implements {1} by itself. Make it a class that derives from {2}, and hand that a lambda or a composed object.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(started =>
    {
        var envelopes = new AllProjectEnvelopes(started.Compilation, started.Options)
            .ToImmutableArray();
        started.RegisterSymbolAction(
            symbol => Report(symbol, envelopes, descriptor),
            SymbolKind.NamedType
        );
    })
)
{
    private static void Report(
        SymbolAnalysisContext context,
        ImmutableArray<INamedTypeSymbol> envelopes,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Symbol is INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct } symbol)
            foreach (var contract in symbol.Interfaces.Select(implemented => implemented.OriginalDefinition))
                foreach (var envelope in
                    envelopes.Where(candidate => IsUsableEnvelope(candidate, contract, context.Compilation))
                        .Take(1)
                )
                    if (!WearsEnvelope(symbol, contract) && !AnswersGenericMember(symbol, contract, envelope))
                        context.ReportDiagnostic(
                            Diagnostic.Create(
                                descriptor,
                                new AuthoredLocation(symbol, context.Options)
                                    .Value(),
                                symbol.Name,
                                contract.Name,
                                envelope.Name
                            )
                        );
    }

    private static bool IsUsableEnvelope(INamedTypeSymbol candidate, INamedTypeSymbol contract, Compilation compilation) =>
        new IsEnvelopeOf(candidate, contract)
            .Holds() &&
        compilation.IsSymbolAccessibleWithin(candidate, compilation.Assembly);

    private static bool WearsEnvelope(INamedTypeSymbol symbol, INamedTypeSymbol contract) =>
        new Lineage(symbol)
            .Any(ancestor =>
                new IsEnvelopeOf(ancestor, contract)
                    .Holds()
            );

    private static bool AnswersGenericMember(INamedTypeSymbol symbol, INamedTypeSymbol contract, INamedTypeSymbol envelope) =>
        contract.GetMembers()
            .OfType<IMethodSymbol>()
            .Any(member => member.IsGenericMethod)
        && (
            IsMadeOfLambdas(symbol, contract, envelope)
            || !envelope.ContainingNamespace
                .GetTypeMembers()
                .Any(neighbour => IsMadeOfLambdas(neighbour, contract, envelope))
        );

    private static bool IsMadeOfLambdas(INamedTypeSymbol symbol, INamedTypeSymbol contract, INamedTypeSymbol envelope) =>
        symbol.TypeKind == TypeKind.Class
        && !symbol.IsAbstract
        && new ImplementsByItself(symbol, contract)
            .Holds()
        && SymbolEqualityComparer.Default.Equals(symbol.ContainingSymbol, envelope.ContainingSymbol)
        && symbol.InstanceConstructors
            .All(constructor =>
                constructor.Parameters.Length > 0
                && constructor.Parameters
                    .All(parameter => parameter.Type.TypeKind == TypeKind.Delegate)
            );

    /// <summary>The abstract classes named an envelope in the projects of the code, those of packages and of the SDK left out.</summary>
    private sealed class AllProjectEnvelopes(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
    {
        public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
            compilation.SourceModule
                .ReferencedAssemblySymbols
                .Append(compilation.Assembly)
                .Where(assembly =>
                    new IsOfTheCode(assembly, compilation, options)
                        .Holds()
                ).SelectMany(assembly => Envelopes(assembly.GlobalNamespace))
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private static IEnumerable<INamedTypeSymbol> Envelopes(INamespaceSymbol space) =>
            space.GetTypeMembers()
                .Where(symbol =>
                    symbol.TypeKind == TypeKind.Class
                    && symbol.IsAbstract
                    && symbol.Name.EndsWith("Envelope", StringComparison.Ordinal)
                ).Concat(
                    space.GetNamespaceMembers()
                        .SelectMany(Envelopes)
                );
    }
}
