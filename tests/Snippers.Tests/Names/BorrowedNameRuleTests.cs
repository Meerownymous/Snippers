using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class BorrowedNameRuleTests
{
    [Theory]
    [InlineData("public interface ISeed { string Name(); }", "public sealed class Seed { }")]
    [InlineData("public interface ISeed<T> { T Entity(); }", "public sealed class Seed<T> { }")]
    [InlineData("public interface ISeed<T> { T Entity(); }", "public sealed class Seed { }")]
    [InlineData("public interface ISeed { string Name(); }", "public sealed record Seed(string Name);")]
    [InlineData("public interface ISeed { string Name(); }", "public readonly struct Seed { }")]
    [InlineData("namespace Garden { public interface ISeed { string Name(); } }", "namespace Shop { public abstract class Seed { } }")]
    [InlineData("public interface ISeed { string Name(); } public interface IPlant { string Name(); }", "public sealed class Seed : IPlant { public string Name() => \"\"; }")]
    public void Rule_ReportsAClassNamedLikeAnInterfaceItDoesNotImplement(string contract, string snippet) =>
        Assert.Equal(
            ["SNIP4015_BorrowedName"],
            new ReportedIds(new BorrowedNameRule(), $"{contract}\n{snippet}")
        );

    [Theory]
    [InlineData("public sealed class Seed : ISeed { public string Name() => \"\"; }")]
    [InlineData("public abstract class SeedEnvelope : ISeed { public string Name() => \"\"; } public sealed class Seed : SeedEnvelope { }")]
    [InlineData("public sealed class Seeds { }")]
    [InlineData("public sealed class SeedRecord { }")]
    [InlineData("public interface Seed { string Name(); }")]
    [InlineData("public enum Seed { Bean }")]
    [InlineData("public sealed class Garden { public sealed record Seed(string Name); }")]
    [InlineData("public static class Garden { public interface ITree { string Name(); } } public sealed class Tree { }")]
    public void Rule_PassesAClassThatNobodyTakesForTheInterface(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BorrowedNameRule(), $"public interface ISeed {{ string Name(); }}\n{snippet}")
        );

    [Theory]
    [InlineData("public sealed class Timer { }")]
    [InlineData("using System.Threading; public sealed class Timer { }")]
    public void Rule_PassesTheNameOfAnInterfaceOfDotNet(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BorrowedNameRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Seed { }", "build_property.SnippersProjects = Garden", "SNIP4015_BorrowedName")]
    [InlineData("public sealed class Seed { }", "", "")]
    [InlineData("using Garden.Plants; public sealed class Seed { }", "", "SNIP4015_BorrowedName")]
    [InlineData("global using global::Garden.Plants; public sealed class Seed { }", "", "SNIP4015_BorrowedName")]
    [InlineData("using Garden; public sealed class Seed { }", "", "")]
    [InlineData("using Plants = Garden.Plants; public sealed class Seed { }", "", "")]
    [InlineData("using static Garden.Plants.Tools; public sealed class Seed { }", "", "")]
    [InlineData("using Garden.Plants; public sealed class Root { }", "", "")]
    [InlineData("using Garden.Plants; public sealed class Seed : ISeed { public string Name() => \"\"; }", "", "")]
    public void Rule_CountsAPackageOnceTheCodeImportsItsNamespace(string snippet, string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new BorrowedNameRule(),
                    [
                        CSharpSyntaxTree.ParseText(snippet)
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Garden",
                        [
                            CSharpSyntaxTree.ParseText(
                                """
                                namespace Garden.Plants;
                                public interface ISeed { string Name(); }
                                public static class Tools { }
                                internal interface IRoot { string Name(); }
                                """
                            )
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Fact]
    public void Rule_NamesTheInterface() =>
        Assert.StartsWith(
            "'Seed' reads like an ISeed, and it doesn't implement Garden.ISeed<T>.",
            new ReportedDiagnostics(
                new BorrowedNameRule(),
                "namespace Garden { public interface ISeed<T> { T Entity(); } } public sealed class Seed { }"
            ).Single()
                .GetMessage()
        );
}
