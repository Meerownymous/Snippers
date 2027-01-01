# SNIP1040_CopiedBody: Two classes share a method instead of copying its body

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If we fix a bug in one copy of a method, the other copy keeps it. If a sign-up and a login clean a name differently, a user can't log in. So we
move the method into a class of its own, and both classes take it.

```csharp
public interface ILogin { string Greeting(string entry); }
public interface ISignUp { string Offer(string entry); }

// Breaks the rule
public sealed class PasswordLogin : ILogin
{
    public string Greeting(string entry) => $"Hello {Name(entry)}";

    private static string Name(string entry) =>
        entry.Trim()
            .ToLowerInvariant()
            .Replace(' ', '.')
            .Replace('/', '.')
            .Replace('_', '.');
}

public sealed class MailSignUp : ISignUp
{
    public string Offer(string entry) => $"Join as {Name(entry)}";

    private static string Name(string mail) =>
        mail.Trim()
            .ToLowerInvariant()
            .Replace(' ', '.')
            .Replace('/', '.')
            .Replace('_', '.');
}

// Follows it
public interface IUserNames { string Name(string entry); }

public sealed class CleanedUserNames : IUserNames
{
    public string Name(string entry) =>
        entry.Trim()
            .ToLowerInvariant()
            .Replace(' ', '.')
            .Replace('/', '.')
            .Replace('_', '.');
}

public sealed class PasswordLogin(IUserNames names) : ILogin
{
    public string Greeting(string entry) =>
        $"Hello {names.Name(entry)}";
}

public sealed class MailSignUp(IUserNames names) : ISignUp
{
    public string Offer(string entry) =>
        $"Join as {names.Name(entry)}";
}
```

Each copy gets a report, and the report names the other method.

## What counts as a copy

These differences don't hide a copy:

- other names for the method, its parameters, its local variables and the parameters of the constructor
- another layout or other comments
- an expression after `=>` in place of a block that returns it

The rule only reports two bodies that do the same. If one calls another method, takes another value or returns another
type, both pass. A field or a method of the class counts as the same if its name and its type are the same.

## What passes

| Case | Reason |
| --- | --- |
| a body of fewer than 30 tokens, which are names, signs and values | a class of its own would be longer than the copy |
| two methods of the same class | both copies are in one place |
| a test method | each test shows its whole case |
| a constructor, a property, an operator and a lambda | the rule only compares methods |
| generated code, and a method that only generated code repeats | you can't change the other copy |
| a copy in another project | the rule sees one project at a time |

The build reports a copy. An editor shows it only if it analyzes the whole solution, because the rule has to read every
class first.
