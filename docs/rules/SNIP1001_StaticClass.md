# SNIP1001_StaticClass: A static class holds extension methods

| Tolerant | Harsh |
| --- | --- |
| warning | error |

You can't swap a static method for another one. If we want to test an order without the real tax rate, we pass it
another object. A static class leaves no place for that, so it may only hold extension methods.

```csharp
// Breaks the rule
public static class Tax
{
    public const decimal RATE = 0.19m;
    public static decimal Gross(decimal net) => net * (1 + RATE);
}

// Follows it: another class can take its place
public sealed class GermanTax : ITax
{
    private const decimal RATE = 0.19m;
    public decimal Gross(decimal net) => net * (1 + RATE);
}
```

An extension method lets you read a composition from left to right, as in `posts.Cached()`. The rule is satisfied if the
class has at least one of them. If the class has other public methods too,
[SNIP1010_PublicMember](SNIP1010_PublicMember.md) reports those.

## What passes

- A class with an extension method, or with an `extension(…)` block of C# 14
- The class whose `Main` starts the program
- A class with xunit tests
- A class named like `Assert` of xunit, such as `AssertOrder`, in a project that references xunit

```csharp
public static class AssertOrder
{
    public static void Ships(IOrder order) =>
        Assert.Equal("shipped", order.Status());
}
```
