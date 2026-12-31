using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class ScatteredPartRuleTests
{
    [Theory]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Address Home); }""", """'Wish' contains 'Address' in Wish.Home, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(OneOf<Address, int>[] Homes); }""", """'Placed' contains 'Address' in Placed.Homes, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Placed.Line[] Lines) { public sealed record Line(Address Home); } }""", """'Placed' contains 'Address' in Line.Home, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Wish Wish); }""", """'Placed' contains 'Wish' in Placed.Wish, which is declared outside of it. Nest a record in 'Placed' with the values that this part needs.""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Listed<Address> Homes); }""", """'Wish' contains 'Address' in Wish.Homes, which is declared outside of it. Nest a record in 'Wish' with the values that this part needs.""")]
    public void Rule_ReportsTheMistake(string snippet, string message) =>
        Assert.Equal(
            message,
            string.Join(
                " | ",
                new ReportedDiagnostics(
                    new ScatteredPartRule(),
                    $$"""
                    using System;
                    using System.Threading.Tasks;
                    using OneOf;
                    namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                    public interface IUseCase<TWish, TOutcome> { }
                    public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                    public enum Mood { Glad }
                    public sealed record NoSuchShop(string Name);
                    public sealed record Deleted;
                    public sealed record Listed<T>(T[] Items, Cursor Next);
                    public sealed record Cursor(string Text);
                    public sealed record Address(string City);
                    {{snippet}}
                    """,
                    """
                    snippers.boundary_interfaces = IUseCase
                    snippers.input_name = Wish
                    """
                ).Select(diagnostic => diagnostic.GetMessage())
            )
        );

    [Theory]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed[], NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Task<OneOf<Ordering.Placed, NoSuchShop, Deleted>>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Guid, TimeSpan> {  }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<ValueTuple, Mood> {  }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Deleted> { public sealed record Wish(int Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Listed<Ordering.Placed>> { public sealed record Wish(int Id);public sealed record Placed(int Id); }""")]
    [InlineData("""public sealed class Retrying<TWish, TOutcome> : IUseCase<TWish, TOutcome> { public sealed record Attempt(int Number); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, OneOf<Ordering.Placed, NoSuchShop>> { public sealed record Wish(int Id);public sealed record Placed(int Id); } public sealed class Audited : IUseCase<Ordering.Wish, OneOf<Ordering.Placed, Deleted>> { }""")]
    [InlineData("""public abstract class OrderingEnvelope : IUseCase<OrderingEnvelope.Wish, int> { public sealed record Wish(int Id); } public sealed class Ordering : OrderingEnvelope { }""")]
    [InlineData("""public sealed class Ordering<T> : IUseCase<Ordering<T>.Wish, Ordering<T>.Placed> { public sealed record Wish(T Id); public sealed record Placed(T Id); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, Ordering.Placed> { public sealed record Wish(int Id);public sealed record Placed(Placed.Line[] Lines) { public sealed record Line(Line.Item Item1, Mood Mood) { public sealed record Item(int Id); } } }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Listed<Mood> Moods, Guid Id, OneOf<int, string> Text, Deleted Mark); }""")]
    [InlineData("""public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(int Id) { private Address Home { get; } = new(""); } }""")]
    public void Rule_PassesWhatFollowsTheForm(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new ScatteredPartRule(),
                $$"""
                using System;
                using System.Threading.Tasks;
                using OneOf;
                namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                public interface IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public enum Mood { Glad }
                public sealed record NoSuchShop(string Name);
                public sealed record Deleted;
                public sealed record Listed<T>(T[] Items, Cursor Next);
                public sealed record Cursor(string Text);
                public sealed record Address(string City);
                {{snippet}}
                """,
                """
                snippers.boundary_interfaces = IUseCase
                snippers.input_name = Wish
                """
            )
        );

    [Theory]
    [InlineData("")]
    [InlineData("snippers.boundary_interfaces = IUseCase")]
    [InlineData("snippers.input_name = Wish")]
    [InlineData("snippers.boundary_interfaces = IUseCase\nsnippers.input_name = Wish\nbuild_property.IsTestProject = true")]
    public void Rule_StaysSilentWithoutItsOptions(string editorConfig) =>
        Assert.Empty(
            new ReportedIds(
                new ScatteredPartRule(),
                """
                using System;
                using System.Threading.Tasks;
                using OneOf;
                namespace OneOf { public readonly struct OneOf<T0, T1> { } public readonly struct OneOf<T0, T1, T2> { } }
                public interface IUseCase<TWish, TOutcome> { }
                public abstract class UseCaseEnvelope<TWish, TOutcome> : IUseCase<TWish, TOutcome> { }
                public enum Mood { Glad }
                public sealed record NoSuchShop(string Name);
                public sealed record Deleted;
                public sealed record Listed<T>(T[] Items, Cursor Next);
                public sealed record Cursor(string Text);
                public sealed record Address(string City);
                public sealed class Ordering : UseCaseEnvelope<Ordering.Wish, int> { public sealed record Wish(Address Home); }
                """,
                editorConfig
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ScatteredPartRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
