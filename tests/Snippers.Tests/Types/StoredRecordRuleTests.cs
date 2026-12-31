using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class StoredRecordRuleTests
{
    [Theory]
    [InlineData("IUseCase<int, Order>", "Order is stored")]
    [InlineData("IUseCase<Order, int>", "Order is stored")]
    [InlineData("IUseCase<Order, Order>", "Order is stored")]
    [InlineData("IUseCase<int, Order[]>", "Order is stored")]
    [InlineData("IUseCase<int, (int, Order[][])>", "Order is stored")]
    [InlineData("IUseCase<int, IReadOnlyList<Order>>", "Order is stored")]
    [InlineData("IUseCase<int, Task<Dictionary<int, Order>>>", "Order is stored")]
    [InlineData("IUseCase<int, Func<Order>>", "Order is stored")]
    [InlineData("IUseCase<int, Stamp?>", "Stamp is stored as Order.Stamp")]
    [InlineData("IUseCase<int, Address>", "Address is stored as Order.Customer.Addresses")]
    [InlineData("IUseCase<int, Named>", "Named is stored as Order.Customer")]
    public void Rule_ReportsAStoredRecordInAnArgument(string boundary, string crossing) =>
        Assert.Equal(
            [$"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own."],
            new ReportedDiagnostics(
                new StoredRecordRule(),
                $$"""
                using System; using System.Collections.Generic; using System.Threading.Tasks;
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public abstract record Named(string Name);
                public sealed record Address(string City);
                public sealed record Customer(string Name, Address[] Addresses) : Named(Name);
                public readonly record struct Stamp(int Day);
                public sealed record Order(int Id, Customer Customer, Stamp Stamp);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : {{boundary}} { }
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.storing_types = Blueprint
                """
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("public sealed record Page(Order Order);", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(Line[] Lines); public sealed record Line(Order[] Orders);", "Page.Lines.Orders: Order is stored")]
    [InlineData("public sealed record Page(int Id) { public Order Order => new(Id); }", "Page.Order: Order is stored")]
    [InlineData("public sealed class Page { public Order Order() => new(1); }", "Page.Order: Order is stored")]
    [InlineData("public sealed class Page { public bool Find(out Order order) { order = new(1); return true; } }", "Page.Find: Order is stored")]
    [InlineData("public sealed class Page { public Order Order = new(1); }", "Page.Order: Order is stored")]
    [InlineData("public delegate Order Page();", "Page.Invoke: Order is stored")]
    [InlineData("public interface IPage { Order Order(); } public sealed class Page : IPage { Order IPage.Order() => new(1); }", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(int Total) : Order(1);", "Page: Order is stored")]
    [InlineData("public sealed class Page : System.Collections.Generic.List<Order> { }", "Page: Order is stored")]
    [InlineData("public abstract record Sheet(Order Order); public sealed record Page(int Number) : Sheet(new Order(1));", "Page.Order: Order is stored")]
    [InlineData("public sealed record Page(Box<Page> Next, Box<Order> Order); public sealed record Box<T>(T Value, Box<Box<T>> Inner);", "Page.Order: Order is stored")]
    public void Rule_ReportsAStoredRecordInsideAnOutcome(string outcome, string crossing) =>
        Assert.Equal(
            [$"'Ordering' lets a stored record cross IUseCase: {crossing}. Copy the values that the caller needs into a record of its own."],
            new ReportedDiagnostics(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                {{outcome}}
                public sealed class Ordering : IUseCase<int, Page> { }
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.storing_types = Blueprint
                """
            ).Select(diagnostic => diagnostic.GetMessage())
        );

    [Theory]
    [InlineData("IUseCase<int, Mood>")]
    [InlineData("IUseCase<Guid, string>")]
    [InlineData("IUseCase<int, OrderView[]>")]
    [InlineData("IUseCase<int, Summary>")]
    [InlineData("IUseCase<int, Ledger>")]
    [InlineData("IUseCase<int, object>")]
    [InlineData("IQuestion<Order>")]
    public void Rule_PassesWhatIsNotStored(string boundary) =>
        Assert.Empty(
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                using System;
                public interface IUseCase<TWish, TOutcome> { }
                public interface IQuestion<T> { }
                public sealed class Blueprint<T> { }
                public enum Mood { Glad }
                public sealed record Summary(string Text);
                public sealed record Order(Guid Id, string Text, Mood Mood) { public Summary Summary => new(Text); }
                public sealed record OrderView(Guid Id, string Text, Mood Mood);
                public sealed class Ledger
                {
                    private readonly Order newest = new(Guid.Empty, "", Mood.Glad);
                    public static Order Sample() => new(Guid.Empty, "", Mood.Glad);
                    public string Text() => newest.Text;
                }
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Ordering : {{boundary}} { }
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Ordering : UseCaseEnvelope<int, Order> { }")]
    [InlineData("public abstract class Base : IUseCase<int, Order> { } public sealed class Ordering : Base { }")]
    [InlineData("public interface IOrdering : IUseCase<int, Order> { } public sealed class Ordering : IOrdering { }")]
    [InlineData("public sealed class Ordering { public object UseCase() => new Mapped<int, Order>(); }")]
    [InlineData("public sealed class Ordering { public Mapped<int, Order> UseCase() => new(); }")]
    [InlineData("public sealed class Counting : IUseCase<int, int> { } public sealed class Ordering { public object UseCase() => new Converted<int, int, Order>(new Counting(), id => new(id)); }")]
    [InlineData("public sealed class Counting : IUseCase<int, Order> { } public sealed class Ordering { public object UseCase() => new Retrying<int, Order>(new Counting()); }")]
    public void Rule_ReportsEachBoundaryOnce(string snippet) =>
        Assert.Equal(
            ["SNIP1032_StoredRecord"],
            new ReportedIds(
                new StoredRecordRule(),
                $$"""
                public interface IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public sealed class Mapped<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public sealed class Retrying<TWish, TOutcome>(IUseCase<TWish, TOutcome> inner) : IUseCase<TWish, TOutcome> { public object Inner() => inner; }
                public sealed class Converted<TWish, T, TOutcome>(IUseCase<TWish, T> inner, System.Func<T, TOutcome> convert) : IUseCase<TWish, TOutcome> { public object Parts() => (inner, convert); }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class OrderBlueprint { public object Stored() => new Blueprint<Order[]>(); }
                {{snippet}}
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.storing_types = Blueprint
                """
            )
        );

    [Fact]
    public void Rule_PassesAGenericDecorator() =>
        Assert.Empty(
            new ReportedIds(
                new StoredRecordRule(),
                """
                public interface IUseCase<TWish, TOutcome> { }
                public sealed class Blueprint<T> { }
                public record Order(int Id);
                public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                public sealed class Retrying<TWish, TOutcome>(IUseCase<TWish, TOutcome> inner) : IUseCase<TWish, TOutcome> { public object Inner() => inner; }
                public static class UseCaseSmarts
                {
                    public static IUseCase<TWish, TOutcome> Retrying<TWish, TOutcome>(this IUseCase<TWish, TOutcome> inner) => new Retrying<TWish, TOutcome>(inner);
                }
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.storing_types = Blueprint
                """
            )
        );

    [Theory]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Entities", "SNIP1032_StoredRecord,SNIP1032_StoredRecord")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Entities.Values", "SNIP1032_StoredRecord,SNIP1032_StoredRecord")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.inner_namespaces = Shop.Ent", "")]
    [InlineData("snippers.boundary_interfaces = IUseCase", "")]
    [InlineData("snippers.inner_namespaces = Shop.Entities", "")]
    [InlineData("", "")]
    public void Rule_ReportsWhatAnInnerNamespaceHolds(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    """
                    namespace Shop.Entities { public sealed record Order(int Id, Values.Address Address); }
                    namespace Shop.Entities.Values { public sealed record Address(string City); public enum Mood { Glad } }
                    namespace Shop.UseCases
                    {
                        public interface IUseCase<TWish, TOutcome> { }
                        public sealed class Ordering : IUseCase<int, Shop.Entities.Order> { }
                        public sealed class Moving : IUseCase<Shop.Entities.Values.Mood, Shop.Entities.Values.Address> { }
                    }
                    """,
                    editorConfig
                )
            )
        );

    [Theory]
    [InlineData("build_property.SnippersProjects = Shop", "SNIP1032_StoredRecord")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ',',
                new ReportedIds(
                    new StoredRecordRule(),
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            public interface IUseCase<TWish, TOutcome> { }
                            public sealed class Blueprint<T> { }
                            public sealed class Shop { public object Stored() => new Blueprint<Order>(); }
                            public sealed class Ordering : IUseCase<int, Address> { }
                            """,
                            path: "Ordering.cs"
                        )
                    ],
                    $"snippers.boundary_interfaces = IUseCase\nsnippers.storing_types = Blueprint\n{editorConfig}",
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText("public sealed class Address { public string City { get; set; } = \"\"; } public sealed class Order { public Address Address { get; set; } = new(); }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new StoredRecordRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
