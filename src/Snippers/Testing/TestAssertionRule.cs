using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Testing;

/// <summary>A rule that reports a test that asserts more than once.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAssertionRule() : RuleEnvelope(
    "SNIP5002_TestAssertion",
    "A test asserts once",
    "'{0}' asserts {1} times. Split it into one test for each fact, or state the facts as one value and compare that.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        start.RegisterSymbolAction(
            symbol => Report(symbol, start.Compilation, descriptor),
            SymbolKind.Method
        )
    )
)
{
    private static void Report(SymbolAnalysisContext context, Compilation compilation, DiagnosticDescriptor descriptor)
    {
        if (new IsTest(context.Symbol)
            .Holds()
        )
            foreach (var count in
                context.Symbol.DeclaringSyntaxReferences
                    .Select(reference =>
                        new AssertingCalls(
                            compilation,
                            reference.GetSyntax(context.CancellationToken)
                        ).Count()
                    ).Where(count => count > 1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(context.Symbol, context.Options)
                            .Value(),
                        context.Symbol.Name,
                        count
                    )
                );
    }

    /// <summary>The calls within a test that assert, less those that only hand their value to another assertion.</summary>
    private sealed class AssertingCalls(Compilation compilation, SyntaxNode test) : IEnumerable<InvocationExpressionSyntax>
    {
        public IEnumerator<InvocationExpressionSyntax> GetEnumerator() =>
            OwnCalls(test)
                .Where(call => ReachesAssertion(call) && !IsHandedToAssertion(call) && !IsWithinCollectionAssertion(call))
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private static IEnumerable<InvocationExpressionSyntax> OwnCalls(SyntaxNode declaration) =>
            declaration.DescendantNodes(node => node == declaration || node is not LocalFunctionStatementSyntax)
                .OfType<InvocationExpressionSyntax>();

        private bool ReachesAssertion(InvocationExpressionSyntax call)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Queue<IMethodSymbol>(
                InvokedMethods(call)
            );
            var asserts = false;
            while (!asserts && pending.Count > 0)
            {
                var method = pending.Dequeue();
                asserts = IsAssertion(method);
                if (!asserts && seen.Add(method.OriginalDefinition))
                    foreach (var reached in MethodsCalledWithin(method))
                        pending.Enqueue(reached);
            }
            return asserts;
        }

        private IEnumerable<IMethodSymbol> MethodsCalledWithin(IMethodSymbol method) =>
            method.DeclaringSyntaxReferences
                .Where(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree))
                .SelectMany(reference => OwnCalls(reference.GetSyntax()))
                .SelectMany(InvokedMethods);

        private IEnumerable<IMethodSymbol> InvokedMethods(InvocationExpressionSyntax call) =>
            new[]
            {
                compilation.GetSemanticModel(call.SyntaxTree)
                    .GetSymbolInfo(call)
                    .Symbol
            }.OfType<IMethodSymbol>();

        private bool IsWithinCollectionAssertion(InvocationExpressionSyntax call) =>
            call.Ancestors()
                .OfType<InvocationExpressionSyntax>()
                .SelectMany(InvokedMethods)
                .Any(method => IsOfXunit(method) && method.Name is "All" or "AllAsync" or "Collection" or "CollectionAsync");

        private bool IsHandedToAssertion(InvocationExpressionSyntax call) =>
            InvokedMethods(call)
                .Any(method => !method.ReturnsVoid && IsAssertion(method))
            && call.Ancestors()
                .TakeWhile(ancestor => ancestor is not (StatementSyntax or AnonymousFunctionExpressionSyntax))
                .OfType<InvocationExpressionSyntax>()
                .SelectMany(InvokedMethods)
                .Any(IsAssertion);

        private static bool IsAssertion(IMethodSymbol method) =>
            IsOfXunit(method) && !method.Name.StartsWith("Skip", StringComparison.Ordinal)
            || method.Name.StartsWith("Verify", StringComparison.Ordinal) && IsOfRoslynTesting(method.ContainingNamespace);

        private static bool IsOfXunit(IMethodSymbol method) =>
            method.ContainingType?.ToDisplayString() == "Xunit.Assert";

        private static bool IsOfRoslynTesting(INamespaceSymbol space) =>
            space.ToDisplayString() is var name
            && name.StartsWith("Microsoft.CodeAnalysis.", StringComparison.Ordinal)
            && name.EndsWith(".Testing", StringComparison.Ordinal);
    }
}
