# SNIP2007_NeedlessBreak: One plain value stays on the line of its parentheses

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a line break to separate steps. Around one plain value it separates nothing, and the reader has to read three
lines for one word.

```csharp
// Breaks the rule
var wish = new(
    Guid.NewGuid()
);

// Follows it
var wish = new(Guid.NewGuid());
```

A plain value is a name, a literal, or a call or construction without arguments, and any members may follow it. The rule
checks the parentheses of a call, a group, an `if` and a `while`, and a single name between angle brackets.

## What passes

| What | Why |
| --- | --- |
| a value that spans lines itself | each of its lines has a step |
| a call with arguments | [SNIP2005_StepLine](SNIP2005_StepLine.md) says where it begins a line |
| two arguments or more | one below the other, they read as a list |
| a text that makes its line longer than 120 characters | you would have to scroll to read it |
| a value next to a comment or a directive | the comment or directive needs its line |
