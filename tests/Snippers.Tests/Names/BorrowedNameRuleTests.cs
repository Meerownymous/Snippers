using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class BorrowedNameRuleTests
{
    [Theory]
    [InlineData("public interface IInvoice { string Name(); }", "public sealed class Invoice { }")]
    [InlineData("public interface IInvoice<T> { T Content(); }", "public sealed class Invoice<T> { }")]
    [InlineData("public interface IInvoice<T> { T Content(); }", "public sealed class Invoice { }")]
    [InlineData("public interface IInvoice { string Name(); }", "public sealed record Invoice(string Name);")]
    [InlineData("public interface IInvoice { string Name(); }", "public readonly struct Invoice { }")]
    [InlineData("namespace Library { public interface IInvoice { string Name(); } }", "namespace Shop { public abstract class Invoice { } }")]
    [InlineData("public interface IInvoice { string Name(); } public interface IReport { string Name(); }", "public sealed class Invoice : IReport { public string Name() => \"\"; }")]
    public void Rule_ReportsAClassNamedLikeAnInterfaceItDoesNotImplement(string contract, string snippet) =>
        Assert.Equal(
            ["SNIP4015_BorrowedName"],
            new ReportedIds(new BorrowedNameRule(), $"{contract}\n{snippet}")
        );

    [Theory]
    [InlineData("public sealed class Invoice : IInvoice { public string Name() => \"\"; }")]
    [InlineData("public abstract class InvoiceEnvelope : IInvoice { public string Name() => \"\"; } public sealed class Invoice : InvoiceEnvelope { }")]
    [InlineData("public sealed class Invoices { }")]
    [InlineData("public sealed class InvoiceRecord { }")]
    [InlineData("public interface Item { string Name(); } public sealed class tem { }")]
    [InlineData("public interface Invoice { string Name(); }")]
    [InlineData("public enum Invoice { Paid }")]
    [InlineData("public sealed class Library { public sealed record Invoice(string Name); }")]
    [InlineData("public static class Library { public interface IReceipt { string Name(); } } public sealed class Receipt { }")]
    public void Rule_PassesAClassThatNobodyTakesForTheInterface(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BorrowedNameRule(), $"public interface IInvoice {{ string Name(); }}\n{snippet}")
        );

    [Theory]
    [InlineData("public sealed class Timer { }")]
    [InlineData("using System.Threading; public sealed class Timer { }")]
    public void Rule_PassesTheNameOfAnInterfaceOfDotNet(string snippet) =>
        Assert.Empty(
            new ReportedIds(new BorrowedNameRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Invoice { }", "build_property.SnippersProjects = Library", "SNIP4015_BorrowedName")]
    [InlineData("public sealed class Invoice { }", "", "")]
    [InlineData("using Library.Billing; public sealed class Invoice { }", "", "SNIP4015_BorrowedName")]
    [InlineData("global using global::Library.Billing; public sealed class Invoice { }", "", "SNIP4015_BorrowedName")]
    [InlineData("namespace Shop; using Library.Billing; public sealed class Invoice { }", "", "SNIP4015_BorrowedName")]
    [InlineData("namespace Shop { using Library.Billing; public sealed class Invoice { } }", "", "SNIP4015_BorrowedName")]
    [InlineData("namespace Library { using Billing; public sealed class Invoice { } }", "", "SNIP4015_BorrowedName")]
    [InlineData("namespace Library.Billing { public sealed class Invoice { } }", "", "")]
    [InlineData("public sealed class Invoice { public Library.Billing.IInvoice[] All() => []; }", "", "")]
    [InlineData("using Library; public sealed class Invoice { }", "", "")]
    [InlineData("using Billing = Library.Billing; public sealed class Invoice { }", "", "")]
    [InlineData("using static Library.Billing.Tools; public sealed class Invoice { }", "", "")]
    [InlineData("using Library.Billing; public sealed class Ledger { }", "", "")]
    [InlineData("using Library.Billing; public sealed class Invoice : IInvoice { public string Name() => \"\"; }", "", "")]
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
                        "Library",
                        [
                            CSharpSyntaxTree.ParseText(
                                """
                                namespace Library.Billing;
                                public interface IInvoice { string Name(); }
                                public static class Tools { }
                                internal interface ILedger { string Name(); }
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
            "'Invoice' reads like an IInvoice, and it doesn't implement Library.IInvoice<T>.",
            new ReportedDiagnostics(
                new BorrowedNameRule(),
                "namespace Library { public interface IInvoice<T> { T Content(); } } public sealed class Invoice { }"
            ).Single()
                .GetMessage()
        );
}
