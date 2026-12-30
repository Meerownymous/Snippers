# SNIP2004_ExpressionBodyLine: A broken expression body begins below its arrow

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a signature separately from the body below it. If the body is a chain or a conditional that spans lines,
it begins on the next line. The line of the signature then ends with `=>`, or with `=> await`.

```csharp
// Breaks the rule
public int Drafts() => posts.Where(post => post.IsDraft)
    .Count();

// Follows it
public int Drafts() =>
    posts.Where(post => post.IsDraft)
        .Count();

// Follows it, with an await
public async Task<Order[]> Open() => await
    orders.Where(order => order.IsOpen)
        .ToArrayAsync();
```

An `=>` that begins a line breaks the rule, and so does an `await` on the line below its `=>`.

## What passes

- A body on the line of its signature.
- One call or construction after the `=>` whose arguments span lines.
- A lambda, because the rule only checks the bodies of members and local functions.
- An `=>` or an `await` right after a directive such as `#if`, because there is no line above that it could end.
