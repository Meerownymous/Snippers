# SNIP2001_ClosingParenthesis: A closing parenthesis is level with its opening line

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see where a call ends without counting parentheses. If a `)` begins a line and is level with the line that
opened its pair, you see it at a glance. The rule applies to every pair that spans lines: arguments, parameters,
conditions and groups.

```csharp
// Breaks the rule
var invoice = new Invoice(
    order,
    customer);

// Follows it
var invoice = new Invoice(
    order,
    customer
);
```

## What passes

- A pair on one line.
- A `)` after other closing signs that begin the line: `});` closes a lambda and its call.
- A pair whose opening line begins with the text of a string, because such a line has no indentation of its own.

## Options

The rule compares widths. One level is as wide as the `indent_size` in your `.editorconfig`. If that is missing, the
rule takes the `tab_width`, and without either it takes 4. A tab counts as one level.
