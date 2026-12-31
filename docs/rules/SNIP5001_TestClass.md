# SNIP5001_TestClass: A test class holds only tests

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see all cases of a class at once when we open its tests. A helper between them makes the cases harder to
find, and with a field one test can depend on another.

```csharp
// Breaks the rule
public sealed class CartTests
{
    [Fact]
    public void Total_AddsUpItsItems() =>
        Assert.Equal(7, Filled().Total());

    private static Cart Filled() => new(3, 4);
}

// Follows it
public sealed class CartTests
{
    [Fact]
    public void Total_AddsUpItsItems() =>
        Assert.Equal(
            7,
            new GivenCart()
                .Total()
        );
}
```

A test class is a class that declares an xunit test. The rule reports everything else in it, public or private: a
method, a nested class, a constant, a field, a property and a constructor.

## What passes

An explicit implementation of an interface passes, such as `Task IAsyncLifetime.InitializeAsync()`. Only xunit can call
it there, and no test can.

## Where the rest goes

- If only one test needs it, put it in that test.
- If several tests need it, give it its own class next to them, and name the class after what it is: `GivenCart`.
- The data of a theory gets its own class too, and the theory names it:

```csharp
public sealed class GivenPrices() : TheoryData<int>(3, 4);

public sealed class PriceTests
{
    [Theory]
    [ClassData(typeof(GivenPrices))]
    public void Price_IsPayable(int price) =>
        Assert.True(price > 0);
}
```

## What a fixture does

A fixture sets something up before the tests and cleans it up after them. Here the test creates the object that it
needs. A reader sees it there, and no test finds anything left over from another one:

```csharp
[Fact]
public async Task Count_StartsAtZero()
{
    await using var orders = new GivenOrders();
    Assert.Equal(0, await orders.Count());
}
```

Some objects only come from xunit through the constructor, such as its output or a fixture that several classes share.
Mark that constructor with a pragma and a comment that gives the reason:

```csharp
// xunit only passes its output to a constructor.
#pragma warning disable SNIP5001_TestClass
public sealed class CartTests(ITestOutputHelper output)
#pragma warning restore SNIP5001_TestClass
{
    [Fact]
    public void Total_IsWrittenDown() =>
        output.WriteLine("7");
}
```
