# SNIP2005_StepLine: A line holds one step

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read one step per line, and a diff should only show the step that changed. A step is a call or a
construction. The length of a line doesn't matter.

```csharp
// Breaks the rule
var sum = Math.Round(Math.Max(order.Total, invoice.Total));
var drafts = posts.Where(post => post.IsDraft).Count();

// Follows it
var sum = Math.Round(
    Math.Max(order.Total, invoice.Total)
);
var drafts = posts.Where(post => post.IsDraft)
    .Count();
```

These begin a new line:

- Every call after the first one of its chain, unless it follows a closing line: `).Count()`.
- Each argument of a call, if one of them contains a call with arguments. The same applies to the items of a collection
  expression.
- A body of more than one step, below its `=>`, and the source of a `foreach`, below its `in`.

```csharp
foreach (var post in
    posts.Where(post => post.IsDraft)
        .OrderBy(post => post.Title)
)
    Show(post);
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
| everything inside an interpolated string or an attribute | `$"{posts.Distinct().Count()}"` |
| a chain that starts at a value written out in the code | `"draft,paid".Split(',').Count()` |

A construction of values only takes names, literals and the values above. If it takes another construction with
arguments, it is a step, just like a call with arguments: `new Cached(new Posts(db))`.
