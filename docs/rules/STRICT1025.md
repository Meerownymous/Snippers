# STRICT1025: An extension method only wraps

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to swap what does the work, and to test it by itself. Nobody can swap an extension method, for it is static. So
it builds an object or makes one call, and the work stands in a class.

```csharp
// Breaks the rule
public static class OrderSmarts
{
    public static bool IsLarge(this Order order) =>
        order.Total > 1000m;
}

// Follows it
public sealed class IsLarge(Order order) : IFact
{
    public bool Holds() => order.Total > 1000m;
}

public static class LargeOrderSmarts
{
    public static bool IsLarge(this Order order) =>
        new IsLarge(order)
            .Holds();
}
```

## What passes

| The method | Example |
| --- | --- |
| builds an object | `new CachedPosts(posts)` |
| builds one of others | `new CachedPosts(new SortedPosts(posts))` |
| makes one call on what it extends | `posts.Sorted()` |
| makes one call on what it builds | `new IsLarge(order).Holds()` |
| hands over a function | `new AsPosts(id => posts.Post(id))` |

A value that is handed over is a parameter, a constant, a static member or a function. A function runs later, so its body
is free. A call of an extension method may be handed over too: `new CachedPosts(posts.Sorted())`.

## What it reports

| The method | Example |
| --- | --- |
| makes a second call on the result of the first | `posts.Where(liked).Any()` |
| calls a method to get a value it hands over | `new GivenPosts(posts.All())` |
| reads a property | `order.Total` |
| calculates, compares or chooses | `known ? post : other` |
| calls a static method that extends nothing | `Sorted(posts)` |
| awaits | `(await posts).First()` |
| has several statements, or none | `var all = posts.All(); return all;` |

The report stands at the first piece of work.
