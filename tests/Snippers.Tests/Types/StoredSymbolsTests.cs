using System;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class StoredSymbolsTests
{
    [Fact]
    public void Symbols_StopWhenTheRunIsCancelled()
    {
        var compilation = CSharpCompilation.Create(
            "Shop",
            [
                CSharpSyntaxTree.ParseText("namespace Shop.Entities { public sealed record Order(int Id); }", path: "Order.cs")
            ]
        );
        Assert.Throws<OperationCanceledException>(() =>
            new StoredSymbols(
                compilation,
                [
                    ..new DeclaredSymbols(compilation.GlobalNamespace)
                ],
                new AnalyzerOptions(
                    [],
                    new EditorConfigOptions("snippers.inner_namespaces = Shop.Entities")
                ),
                new CancellationToken(true)
            ).ToArray()
        );
    }
}
