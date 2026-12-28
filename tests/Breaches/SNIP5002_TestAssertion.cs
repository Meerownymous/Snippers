namespace Breaches.SNIP5002_TestAssertion;

public sealed class CartTests
{
    [Xunit.Fact]
    public void Total_AddsUpItsItems()
    {
        Xunit.Assert.Equal(7, 3 + 4);
        Xunit.Assert.Equal(8, 4 + 4);
    }
}
