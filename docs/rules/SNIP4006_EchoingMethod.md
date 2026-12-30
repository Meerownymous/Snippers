# SNIP4006_EchoingMethod: A method that gives back what it is handed names the change

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see at the call what happens to the argument. If a method takes posts and returns posts, it did something to
them. The name `Posts` only repeats the signature and doesn't tell us what changed.

```csharp
// Breaks the rule
public interface IModeration { IPosts Posts(IPosts posts); }

// Follows it
public interface IModeration { IPosts Moderated(IPosts posts); }
```

A participle works best, because it takes its noun from the argument: `moderation.Moderated(posts)`. The rule looks
through a `Task` and reports the method where its name was chosen.

## Your own exceptions

Sometimes the repeated word is the best name for a method. List such methods in the `.editorconfig`, separated by
commas:

```ini
[*.cs]
snippers.echoing_methods = Posts, Orders
```
