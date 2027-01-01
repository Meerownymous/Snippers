# SNIP4015_BorrowedName: A class doesn't borrow the name of an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Whoever knows an `IPayment` expects a `Payment` to be one. If the class doesn't implement the interface, they pass it to
a method that takes an `IPayment`, and the code doesn't compile. A name of its own prevents this.

```csharp
public interface IPayment { bool IsSettled(); }

// Breaks the rule
public sealed class Payment(string card, decimal amount)
{
    public string Text() => $"{card}: {amount}";
}

// Follows it
public sealed record CardCharge(string Card, decimal Amount);
```

If the class implements the interface, [SNIP4001_InterfaceNoun](SNIP4001_InterfaceNoun.md) asks for a word that says what
is special about it, such as `CardPayment`.

The rule ignores type parameters: a `Payment` borrows the name of an `IPayment<T>` too.

## Which interfaces count

| The interface comes from | It counts |
| --- | --- |
| your own code, including the projects that you reference | always |
| a package | if a `using` directive in any file of your project names its namespace |
| a package or framework whose namespace begins with `System`, `Microsoft` or `Xunit` | never, because .NET itself has a `Timer` next to its `ITimer` |

A package often brings other packages along. You never see their interfaces, so nobody mixes them up with your classes.

## What passes

- A class or record inside another class, because you read it with that class: `Order.Payment`
- An interface inside a class, for the same reason
- An enum
- A class whose project uses the package without a `using` directive: it writes the full name, or its own namespace is
  that of the package
