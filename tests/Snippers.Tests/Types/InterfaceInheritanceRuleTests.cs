using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class InterfaceInheritanceRuleTests
{
    [Fact]
    public void Rule_ReportsAnInterfaceInheritingAnother() =>
        Assert.Equal(
            ["SNIP1004_InterfaceInheritance"],
            new ReportedIds(
                new InterfaceInheritanceRule(),
                """
                public interface IPosts { string Post(); }
                public interface IArchive : IPosts { int Count(); }
                """
            )
        );

    [Fact]
    public void Rule_ReportsEachInheritedInterface() =>
        Assert.Equal(
            ["SNIP1004_InterfaceInheritance", "SNIP1004_InterfaceInheritance"],
            new ReportedIds(
                new InterfaceInheritanceRule(),
                """
                using System.Collections.Generic;
                public interface IPosts { string Post(); }
                public interface IArchive : IPosts, IEnumerable<string> { int Count(); }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnInterfaceStandingAlone() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceInheritanceRule(),
                "public interface IPosts { string Post(); int Count(); }"
            )
        );

    [Theory]
    [InlineData("System.IDisposable")]
    [InlineData("System.IAsyncDisposable")]
    [InlineData("System.IEquatable<IPosts>")]
    [InlineData("System.IComparable<IPosts>")]
    public void Rule_PassesAContractOfDotNet(string contract) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceInheritanceRule(),
                $$"""public interface IPosts : {{contract}} { string Post(); }"""
            )
        );

    [Fact]
    public void Rule_PassesAClassWithAnInterface() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceInheritanceRule(),
                """
                public interface IPosts { string Post(); }
                public sealed class FilePosts : IPosts { public string Post() => "Hello"; }
                """
            )
        );
}
