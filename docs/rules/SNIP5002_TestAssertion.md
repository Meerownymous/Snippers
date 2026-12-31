# SNIP5002_TestAssertion: A test asserts once

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If a test fails, we want to know which promise broke. The first assertion that fails ends the test, so you wouldn't
learn anything about the second one.

```csharp
// Breaks the rule
[Fact]
public void Cart_IsFilled()
{
    Assert.Equal(2, cart.Count());
    Assert.Equal(7, cart.Total());
}

// Follows it
[Fact]
public void Count_IsThatOfItsItems() =>
    Assert.Equal(
        2,
        new GivenCart()
            .Count()
    );

[Fact]
public void Total_AddsUpItsItems() =>
    Assert.Equal(
        7,
        new GivenCart()
            .Total()
    );
```

## What counts

- Each call of a method of `Xunit.Assert`.
- Each call of a helper or a local function that asserts, no matter how deep the assertion is in the project of the
  test.
- `Assert.Multiple`, and also each assertion in it.
- Each `Verify` method of the packages that test a Roslyn analyzer.

## What doesn't count

- An assertion that passes its value to another one: `Assert.Equal(3, Assert.Single(prices))` asserts once.
- The assertions about each element within `Assert.All` and `Assert.Collection`.
- `Assert.Skip` and similar methods, because they skip the test.
- A helper in another project or in a package that asserts, because the rule only reads the code of the test's own
  project.
