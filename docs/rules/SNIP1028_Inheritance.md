# SNIP1028_Inheritance: A class inherits from an envelope alone

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We build objects from other objects. If our own base class does the work, it is hidden in the inheritance. A reader has
to look for it there, and no test can swap it. A class may inherit from an envelope, because an envelope only passes
calls on.

```csharp
public interface IReport { string Text(); }

// Breaks the rule: the base class does the work
public abstract class TitledText(string title)
{
    public string Titled(string text) => $"{title}: {text}";
}

public sealed class SalesReport(string title)
    : TitledText(title), IReport
{
    public string Text() => Titled("12 orders");
}

// Follows it: the object gets the report it works on
public sealed class TitledReport(string title, IReport report) : IReport
{
    public string Text() => $"{title}: {report.Text()}";
}
```

## A record inherits from nothing

A record contains values, and each record lists its own. If you need one of several records, a `OneOf` lists them:

```csharp
// Breaks the rule
public abstract record Drink(string Name);

public sealed record Coffee(string Name, int Shots) : Drink(Name);

// Follows it: OneOf<Coffee, Tea> is a drink
public sealed record Coffee(string Name, int Shots);

public sealed record Tea(string Name, int Minutes);
```

## What passes

- A class that derives from an envelope, an abstract class whose name ends in `Envelope`: `SalesReport : ReportEnvelope`
- A base class of .NET or of a package, such as `Exception`, because a framework often asks for one

An envelope has no base class itself. If it has one, [SNIP4010_EnvelopeName](SNIP4010_EnvelopeName.md) reports it.
