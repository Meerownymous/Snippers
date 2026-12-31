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
- a construction of values, such as `new Invoice(order, 1)`, as the only argument of a call
- a lambda without a second step, as the only argument of a call

```csharp
// Breaks the rule
var all = posts.Concat(
    new FilePosts(folder)
).Concat(
    new RamPosts(drafts)
);

// Follows it
var all = posts.Concat(new FilePosts(folder))
    .Concat(new RamPosts(drafts));
```

## A call on a new object

If neither the construction nor the call after it has an argument, they stay on one line:

```csharp
// Breaks the rule
var text = new Greeting()
    .Text();

// Follows it
var text = new Greeting().Text();
```

## What passes

| What | Why |
| --- | --- |
| a value that spans lines itself | each of its lines has a step |
| a call with arguments, or a construction that takes another one with arguments | [SNIP2005_StepLine](SNIP2005_StepLine.md) says where it begins a line |
| two arguments or more | one below the other, they read as a list |
| a text, a construction or a lambda that makes its line longer than 120 characters | you would have to scroll to read it |
| a value next to a comment or a directive | the comment or directive needs its line |
