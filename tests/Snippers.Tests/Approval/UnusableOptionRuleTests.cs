using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Approval;
using Xunit;

namespace Snippers.Tests.Approval;

public sealed class UnusableOptionRuleTests
{
    [Theory]
    [InlineData("snippers.boundary_interface = IUseCase", "No rule reads 'snippers.boundary_interface'.")]
    [InlineData("snippers.storing_types = Blueprint<>", "'Blueprint<>' in 'snippers.storing_types' is no simple name. Leave out the namespace and the brackets.")]
    [InlineData("snippers.empty_types = Shop.Nothing", "'Shop.Nothing' in 'snippers.empty_types' is no simple name. Leave out the namespace and the brackets.")]
    [InlineData("snippers.inner_namespaces = Shop.Entities.*", "'Shop.Entities.*' in 'snippers.inner_namespaces' is no namespace. Write its full name.")]
    [InlineData("snippers.inner_namespaces = Shop.entities", "'Shop.entities' in 'snippers.inner_namespaces' is spelled 'Shop.Entities' in the code.")]
    [InlineData("snippers.storing_types = Blueprint\nsnippers.boundary_interfaces = IUsecase", "'IUsecase' in 'snippers.boundary_interfaces' is spelled 'IUseCase' in the code.")]
    [InlineData("snippers.storing_types = tuple", "'tuple' in 'snippers.storing_types' is spelled 'Tuple' in the code.")]
    [InlineData("snippers.boundary_interfaces = IUseCase", "'snippers.boundary_interfaces' does nothing alone. Say what is stored with 'snippers.storing_types', or name the input with 'snippers.input_name'.")]
    [InlineData("snippers.stored_types = Blueprint<>", "'Blueprint<>' in 'snippers.stored_types' is no name. Leave out the brackets.")]
    [InlineData("snippers.stored_types = blueprint", "'blueprint' in 'snippers.stored_types' is spelled 'Blueprint' in the code.")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.input_name = Wish, Request", "'snippers.input_name' has more than one name. Keep one.")]
    [InlineData("snippers.input_name = Wish", "'snippers.input_name' does nothing alone. Name the interface of a use case with 'snippers.boundary_interfaces'.")]
    public void Rule_ReportsAnOptionThatNothingCanUse(string editorConfig, string mistake) =>
        Assert.Equal(
            [$"{mistake} As long as the option is wrong, a rule may miss code that breaks it."],
            new ReportedDiagnostics(
                new UnusableOptionRule(),
                """
                namespace Shop.Entities { public sealed class Blueprint<T> { } }
                namespace Shop
                {
                    public interface IUseCase<TWish, TOutcome> { }
                    public sealed class Ordering : IUseCase<int, int> { }
                    public sealed class Paying : IUseCase<int, int> { }
                }
                """,
                editorConfig
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("")]
    [InlineData("snippers.boundary_interfaces = IUseCase")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.storing_types = Blueprint\nsnippers.inner_namespaces = Shop.Entities\nsnippers.stored_namespaces = Shop.Data")]
    [InlineData("snippers.empty_types = Nothing\nsnippers.echoing_methods = Posts\nsnippers.interfaces_with_remarks = IOrders\nsnippers.interfaces_without_noun = IRule")]
    [InlineData("snippers.empty_types =")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.input_name = Wish\nsnippers.union_types = Result")]
    [InlineData("snippers.stored_types = Stale, Storage.Commits.Stale")]
    [InlineData("other.boundary_interface = IUseCase")]
    public void Rule_PassesOptionsThatOtherProjectsNeed(string editorConfig) =>
        Assert.Empty(
            new ReportedIds(new UnusableOptionRule(), "public sealed class Page { }", editorConfig)
        );

    [Theory]
    [InlineData("public abstract class UseCaseEnvelope<TWish, TOutcome>(IUseCase<TWish, TOutcome> inner) : IUseCase<TWish, TOutcome> { public object Inner() => inner; }", "")]
    [InlineData("public abstract class Asking<TOutcome> : IUseCase<int, TOutcome> { }", "SNIP1034_UnusableOption")]
    public void Rule_PassesAProjectWithOnlyGenericDecorators(string decorator, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new UnusableOptionRule(),
                    $$"""
                    public interface IUseCase<TWish, TOutcome> { }
                    {{decorator}}
                    """,
                    "snippers.boundary_interfaces = IUseCase"
                )
            )
        );

    [Fact]
    public void Rule_PassesABoundaryThatOnlyNamesItsInput() =>
        Assert.Empty(
            new ReportedIds(
                new UnusableOptionRule(),
                """
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Ordering : IUseCase<int, int> { }
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.input_name = Wish
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnOptionOfSeveralFilesOnce() =>
        Assert.Equal(
            ["SNIP1034_UnusableOption"],
            new ReportedIds(
                new UnusableOptionRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed class Cart { }", path: "Cart.g.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Page { }", path: "Page.cs"),
                    CSharpSyntaxTree.ParseText("public sealed class Shop { }", path: "Shop.cs")
                ],
                "snippers.empty_type = Nothing"
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new UnusableOptionRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
