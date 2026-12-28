using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class FieldCountRuleTests
{
    [Theory]
    [InlineData("public class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private readonly int e = 1; }")]
    [InlineData("public struct Report { public Report() { } private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private readonly int e = 1; }")]
    [InlineData("public class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private static int e; }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP1029_FieldCount"],
            new ReportedIds(new FieldCountRule(), snippet)
        );

    [Theory]
    [InlineData("public class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; }")]
    [InlineData("public class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private const int E = 1; }")]
    [InlineData("public class Report(int e) { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; public int Size() => e; }")]
    [InlineData("public class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private int Size { get; } }")]
    [InlineData("public class ReportTests { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; private readonly int e = 1; [Xunit.Fact] public void Holds() { } }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new FieldCountRule(), snippet)
        );

    [Fact]
    public void Rule_PassesFieldsOfAGeneratedFile() =>
        Assert.Empty(
            new ReportedIds(
                new FieldCountRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class Report { private readonly int e = 1; }", path: "Report.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Report { private readonly int a = 1; private readonly int b = 1; private readonly int c = 1; private readonly int d = 1; }", path: "Report.g.cs")
                ]
            )
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new FieldCountRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
