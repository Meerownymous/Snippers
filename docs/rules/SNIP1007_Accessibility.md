# SNIP1007_Accessibility: Everything is public or private

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Whoever uses our code can name, store and compose every object in it. If a class is `internal` and they need it
elsewhere, they have to copy it. A `protected` member ties two classes together, and we can only change both at once.

```csharp
// Breaks the rule
internal abstract class Report
{
    protected abstract string Title();
}

// Follows it: the title is a separate object
public sealed class TitledReport(ITitle title) : IReport
{
    public string Text() => title.Text();
}
```

A class without a keyword is `internal`, so the rule asks for `public` there as well. It also reports `file`,
`protected internal`, `private protected`, and an accessor with one of these keywords.

## What passes

- An `override`, because its base class has already set the keyword
- The primary constructor of an abstract class, which the language makes `protected`
- A finalizer, and the class that the compiler creates from top-level statements
