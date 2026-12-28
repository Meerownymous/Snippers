# SNIP2007_NeedlessBreak: One plain value stays on the line of its parentheses

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a line break to separate steps. Around one plain value it separates nothing, and the reader takes three lines for
one word.

```csharp
// Breaks the rule
var wish = new(
    Guid.NewGuid()
);

// Follows it
var wish = new(Guid.NewGuid());
```

A plain value is a name, a literal, or a call or construction without arguments, with any members behind it. The rule reads
the parentheses of a call, a group, an `if` and a `while`, and a single name between angle brackets.

## What passes

| What | Why |
| --- | --- |
| a value that spans lines itself | each line of it holds a step |
| a call with arguments | [SNIP2005_StepLine](SNIP2005_StepLine.md) says where it begins a line |
| two arguments or more | one below the other, they read as a list |
| a text that makes its line longer than 120 characters | it would run out of sight |
| a value with a comment or a directive beside it | the remark needs its line |
