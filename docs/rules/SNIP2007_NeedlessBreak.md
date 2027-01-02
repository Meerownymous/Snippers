# SNIP2007_NeedlessBreak: One value stays on the line of its parentheses

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a line break to separate steps. Around one value it separates nothing, and the reader has to read three
lines for one.

```csharp
// Breaks the rule
var wish = new(
    Guid.NewGuid()
);

// Follows it
var wish = new(Guid.NewGuid());
```

The rule checks the parentheses of a call, a group, an `if` and a `while`, and a single name between angle brackets.
These count as one value:

- a name, a literal, or a call or construction without arguments, and any members may follow it
- a call on a value with values as arguments, such as `drafts.Of(order)`, as the only argument of a call
- a construction of values, such as `new Invoice(order, 1)` or `new(order, 1)`, or of such constructions, as the only
  argument of a call
- a lambda without a second step, as the only argument of a call

```csharp
// Breaks the rule
var all = posts.Concat(
    drafts.Of(order)
).Concat(
    new RamPosts(drafts)
);

// Follows it
var all = posts.Concat(drafts.Of(order))
    .Concat(new RamPosts(drafts));
```

The closing sign belongs to that line too:

```csharp
// Breaks the rule
Print(new Invoice(order, 1)
);

// Follows it
Print(new Invoice(order, 1));
```

## The condition of an `if` or a `while`

If a condition is one value or one comparison, it begins on the line of its parenthesis. If it is a broken chain, each
further call goes two levels under the `if`, and the `)` stands alone on the last line:

```csharp
// Breaks the rule
if (
    new Overdue(order, clock)
        .Holds()
)
    Remind(order);

// Follows it
if (new Overdue(order, clock)
        .Holds()
)
    Remind(order);
```

The two levels keep the calls apart from the statement below them. A condition that fits on one line stays there:
`if (order.IsOpen)`.

## The variable of a `foreach`

The variable and its `in` stand on the line of the parenthesis. A source over several lines begins below them, one level
in, as [SNIP2005_StepLine](SNIP2005_StepLine.md) asks, and the `)` stands alone:

```csharp
// Breaks the rule
foreach (
    var post in
    posts.Where(post => post.IsDraft)
        .Distinct()
)
    Show(post);

// Follows it
foreach (var post in
    posts.Where(post => post.IsDraft)
        .Distinct()
)
    Show(post);
```

This also applies to `await foreach` and to several variables, such as `var (post, number) in`. A source that fits on
the line stays there: `foreach (var post in posts)`.

## A call on a new object

If neither the construction nor the call after it has an argument, and the chain ends there, they stay on one line:

```csharp
// Breaks the rule
var text = new Greeting()
    .Text();

// Follows it
var text = new Greeting().Text();
```

If the chain goes on, each call may have its own line:

```csharp
var recall = new RamMemory()
    .NewBranch()
    .Recall();
```

## What passes

| What | Why |
| --- | --- |
| a value that spans lines itself, as an argument | each of its lines has a step |
| a condition with `&&` or `\|\|`, or with an operator that begins a line | its parts read as a list, one below the other |
| a condition that first breaks inside the parentheses of a call | the `)` of that call and the `)` of the `if` would stand at the same level |
| an argument of two steps, such as `texts.Of(names.Of(order))` or a chain of two calls | [SNIP2005_StepLine](SNIP2005_StepLine.md) asks for the break |
| an argument with a lambda inside a lambda, such as `posts.Select(post => Task.Run(() => post.Text()))` | it is dense, so you may choose either layout |
| two arguments or more | one below the other, they read as a list |
| a value or a call that makes its line longer than 120 characters, with everything that stays behind it | you would have to scroll to read it |
| a value next to a comment or a directive | the comment or directive needs its line |
