# STRICT1026: An exception to a rule is approved

| Tolerant | Harsh |
| --- | --- |
| silent | error |

An exception invites the next one, for people and language models copy the code they find. One that covers a folder also
covers every file that comes later. So an exception holds for one file, and the maintainer approves it in a list.

```csharp
// Breaks the rule: no list names this file
#pragma warning disable STRICT1002
public sealed class Person(string name) : IName, IGreeting
#pragma warning restore STRICT1002
{
    public string Name() => name;

    public string Greeting() => $"Hello {name}";
}
```

## The list

The file `strictify.exceptions` lies beside the project or in a folder above it. Each line has the rule, the file and the
reason:

```text
# The maintainer alone approves a line.
STRICT1016  src/Shop/ParsedOrder.cs  System.Text.Json answers null
```

A path starts at the folder of the list and names one file. A line without a reason approves nothing. The code still
needs its pragma, so a reader sees the exception where it is.

## What the rule reports

- A pragma that switches off a rule without a line in the list, or one that names no rule and so switches off all
- An attribute `SuppressMessage` for a rule
- A rule in `NoWarn`
- A line in an `.editorconfig` or a `.globalconfig` that sets a rule, or all of them, below `error`
- The key `generated_code` with any value but `false`, for the rules leave out generated code

No pragma, no `.editorconfig` and no `NoWarn` switches this rule off.

## What passes

- An option of a rule, such as `strictify.empty_types`
- The severity `error`
- Any setting with Tolerant, which leaves the severities to the project
