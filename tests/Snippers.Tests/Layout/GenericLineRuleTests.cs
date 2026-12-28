using Snippers.Layout;
using Xunit;

namespace Snippers.Tests.Layout;

public sealed class GenericLineRuleTests
{
    [Theory]
    [InlineData(
        """
        public void Show() =>
            Print<Order,
                Invoice>(order);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print<
                Order, Invoice
            >(order);
        """
    )]
    [InlineData(
        """
        public void Show<TOrder,
            TInvoice>(TOrder order) { }
        """
    )]
    public void Rule_ReportsANameThatSharesItsLine(string member) =>
        Assert.Equal(
            ["SNIP2008_GenericLine"],
            new ReportedIds(
                new GenericLineRule(),
                $"public class Shop\n{{\n{member}\n}}"
            ).Where(id => id.StartsWith("SNIP"))
        );

    [Theory]
    [InlineData(
        """
        public void Show() =>
            Print<
                Order,
                Invoice
            >(order);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print<Order, Invoice>(order);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print<Order>(order);
        """
    )]
    public void Rule_PassesOneNameOnEachLine(string member) =>
        Assert.Empty(
            new ReportedIds(
                new GenericLineRule(),
                $"public class Shop\n{{\n{member}\n}}"
            ).Where(id => id.StartsWith("SNIP"))
        );
}
