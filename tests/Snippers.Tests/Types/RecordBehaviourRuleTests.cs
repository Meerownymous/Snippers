using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class RecordBehaviourRuleTests
{
    [Theory]
    [InlineData("public string Label() => Number;")]
    [InlineData("public string Label => Number.ToUpper();")]
    [InlineData("public string Label { get { return Number; } }")]
    [InlineData("public override string ToString() => Number;")]
    [InlineData("public static Invoice operator +(Invoice left, Invoice right) => left;")]
    [InlineData("public static implicit operator string(Invoice invoice) => invoice.Number;")]
    public void Rule_ReportsARecordWithBehaviour(string member) =>
        Assert.Equal(
            ["SNIP1009_RecordBehaviour"],
            new ReportedIds(
                new RecordBehaviourRule(),
                $$"""public sealed record Invoice(string Number) { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_ReportsARecordThatAnswersAnInterface() =>
        Assert.Equal(
            ["SNIP1009_RecordBehaviour"],
            new ReportedIds(
                new RecordBehaviourRule(),
                """
                public interface ILabel { string Label(); }
                public sealed record Invoice(string Number) : ILabel { string ILabel.Label() => Number; }
                """
            )
        );

    [Theory]
    [InlineData("public string ToString(string? format, System.IFormatProvider? culture) => Number;")]
    [InlineData("string System.IFormattable.ToString(string? format, System.IFormatProvider? culture) => Number;")]
    public void Rule_PassesAMemberOfAPlatformInterface(string member) =>
        Assert.Empty(
            new ReportedIds(
                new RecordBehaviourRule(),
                $$"""public sealed record Invoice(string Number) : System.IFormattable { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_PassesAPropertyOfAPlatformInterface() =>
        Assert.Empty(
            new ReportedIds(
                new RecordBehaviourRule(),
                """
                public sealed record Countdown(int Left) : System.Collections.IEnumerator
                {
                    public object Current => Left;
                    bool System.Collections.IEnumerator.MoveNext() => false;
                    void System.Collections.IEnumerator.Reset() { }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsOwnBehaviourBesideAPlatformMember() =>
        Assert.Equal(
            ["SNIP1009_RecordBehaviour"],
            new ReportedIds(
                new RecordBehaviourRule(),
                """
                public sealed record Invoice(string Number) : System.IFormattable
                {
                    public string ToString(string? format, System.IFormatProvider? culture) => Number;
                    public string Label() => Number;
                }
                """
            )
        );

    [Theory]
    [InlineData("build_property.SnippersProjects = Shop", "SNIP1009_RecordBehaviour")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new RecordBehaviourRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed record Invoice(string Number) : ILabel { public string Label() => Number; }")
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText("public interface ILabel { string Label(); }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Theory]
    [InlineData("public sealed record Invoice(string Number);")]
    [InlineData("public readonly record struct Invoice(string Number);")]
    [InlineData("public sealed record Invoice(string Number) { public int Total { get; init; } = 7; }")]
    [InlineData("public sealed record Invoice(string Number, int Total) { public Invoice(string number) : this(number, 0) { } }")]
    public void Rule_PassesARecordOfValues(string snippet) =>
        Assert.Empty(new ReportedIds(new RecordBehaviourRule(), snippet));

    [Fact]
    public void Rule_PassesAClassWithBehaviour() =>
        Assert.Empty(
            new ReportedIds(new RecordBehaviourRule(), "public sealed class Invoice { public string Number() => \"7\"; }")
        );

    [Fact]
    public void Rule_PassesWhatAGeneratedFileAddsToARecord() =>
        Assert.Empty(
            new ReportedIds(
                new RecordBehaviourRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed partial record Invoice(string Number);", path: "Invoice.cs"),
                    CSharpSyntaxTree.ParseText(
                        "public sealed partial record Invoice { public string AsJson() => Number; }",
                        path: "Invoice.g.cs"
                    )
                ]
            )
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new RecordBehaviourRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
