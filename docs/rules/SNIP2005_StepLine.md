# SNIP2005_StepLine: A line holds one step

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read one step per line, and a diff should only show the step that changed. A step is a call or a
construction. The length of a line doesn't matter.

```csharp
// Breaks the rule
var sum = Math.Round(Math.Max(order.Total, Math.Abs(invoice.Total)));
var drafts = posts.Where(post => post.IsDraft).Count();

// Follows it
var sum = Math.Round(
    Math.Max(
        order.Total,
        Math.Abs(invoice.Total)
    )
);
var drafts = posts.Where(post => post.IsDraft)
    .Count();
```

These begin a new line:

- Every call after the first one of its chain, unless it follows a closing line: `).Count()`.
- Each argument of a call, if one of them contains a call with arguments. The same applies to the items of a collection
  expression.
- A body of more than one step, below its `=>`, and the source of a `foreach` with several steps or lines, below its `in`.

```csharp
foreach (var post in
    posts.Where(post => post.IsDraft)
        .OrderBy(post => post.Title)
)
    Show(post);
```

## A text at the start of a call

A text that a call begins with may stay on the line of the call, if more arguments follow. We can then read the verb and
the path of a route at one glance:

```csharp
new Post("/orders",
    new OrderAnswer(orders.Placed(order))
);
```

The text may also be a constant, a variable, an interpolated string or the result of one call: `new Get(PATH,`. A raw
string or a text of several lines begins a new line, as any other argument does.

## One step as the only argument

If there is only one argument, and it is one step on values, it stays on the line of its call:

```csharp
// Follows it
var total = Math.Round(Math.Max(order.Total, invoice.Total));
Show(new Cached(new Posts(db)));
```

[SNIP2007_NeedlessBreak](SNIP2007_NeedlessBreak.md) reports a break around it. The only item of a collection expression
may stay too: `[Math.Abs(total)]`.

If the step takes another call with arguments, or if another call follows it in its chain, the argument begins a new
line:

```csharp
Show(
    texts.Of(names.Of(order))
);
```

## What passes

These count as values, and any number of them may share a line:

| What | Example |
| --- | --- |
| a call without arguments | `Show(order.Invoice())` |
| a call without arguments on a construction without arguments | `Show(new Greeting().Text())` |
| a target-typed construction | `Show(new(order))` |
| a construction of values | `Show(new Invoice(order, 1))` |
| a lambda with one call | `posts.Any(post => known.Contains(post))` |
| a lambda inside such a lambda, on one line or with a break around the argument | `Task.WhenAll(posts.Select(post => Task.Run(() => post.Text())))` |
| everything inside an interpolated string or an attribute | `$"{posts.Distinct().Count()}"` |
| a chain that starts at a value written out in the code | `"draft,paid".Split(',').Count()` |

A construction of values only takes names, literals and the values above. If it takes another construction with
arguments, it is a step, just like a call with arguments: `new Cached(new Posts(db))`. A target-typed construction
counts the same way.
