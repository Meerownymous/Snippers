namespace Passes.SNIP1001_StaticClass;

// xunit comes from a package.
public static class AssertOrder
{
    public static void Ships(string status) => Xunit.Assert.Equal("shipped", status);
}
