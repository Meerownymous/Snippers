# SNIP2002_ChainLine: A broken chain takes a line for each further call

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a chain as a list of its steps. If one call of it begins a line, each further call begins one too, one
level deeper than the line where the chain starts. The first line keeps one step: a name with its first call, or just a
construction. A construction without arguments may also keep a call without arguments: `new Greeting().Text()`.

```csharp
// Breaks the rule: two steps share the first line
var drafts = posts.Where(post => post.IsDraft).Distinct()
    .Count();

// Follows it
var drafts = posts.Where(post => post.IsDraft)
    .Distinct()
    .Count();

// Follows it too
var drafts = new FilePosts(folder)
    .Drafts()
    .Count();
```

A `?.` counts like a `.`.

## In the condition of an `if` or a `while`

If the chain begins on the line of the parenthesis, its calls go two levels deeper. One level would put them level with
the statement below:

```csharp
if (posts.Where(post => post.IsDraft)
        .Any()
)
    Show(posts);
```

This only applies to a condition of one value or one comparison. If `&&` or `||` joins several, one level stays enough.

## What passes

| What | Why |
| --- | --- |
| a chain on one line | [SNIP2005_StepLine](SNIP2005_StepLine.md) decides where it breaks |
| a call after a closing line: `).Distinct()` | [SNIP2006_ClosingLine](SNIP2006_ClosingLine.md) wants it there |
| a `.` right below a closing line, at any depth | [SNIP2006_ClosingLine](SNIP2006_ClosingLine.md) wants it after that line |
| a property next to a call: `order.Invoice().Total` | it isn't a step |
| a first call next to a value: `"draft,paid".Split(',')` | a value written out in the code isn't a step |
| calls at any depth after a string over several lines | its quotes have their own depth |

## Options

One level is as wide as the `indent_size` in your `.editorconfig`. If that is missing, the rule takes the `tab_width`,
and without either it takes 4. A tab counts as one level.

```ini
[*.cs]
indent_size = 2
```
