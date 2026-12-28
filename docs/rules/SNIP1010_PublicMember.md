# SNIP1010_PublicMember: A public member is defined by an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A caller knows an object by its interface. A public method that the interface leaves out can only be called by someone
who knows the class. A getter hands out what the object holds, and then the work on it spreads over its callers.

```csharp
// Breaks the rule
public sealed class RamCart(decimal[] prices) : ICart
{
    public decimal[] Prices { get; } = prices;
}

// Follows it: the cart does the sum, and ICart declares it
public sealed class RamCart(decimal[] prices) : ICart
{
    public decimal Total() => prices.Sum();
}
```

In a class or struct the rule reports each public method, property, field, constant and event that no interface defines.
In a record it reports public behaviour. In an interface it reports each property.

## What passes

- Constructors, and an `override`
- The values of a record
- Tests of xunit and extension methods
- A property that an interface of .NET or of a package asks for, such as `Count`
- The properties and fields of an attribute, the members of a `ref struct`, and `Main`

## A framework that calls public members

Some frameworks find the members of a class by their names or attributes, and no interface declares them:

| The class | What the framework asks for |
| --- | --- |
| a controller of ASP.NET Core | a public method for each action |
| a hub of SignalR | a public method for each message |
| a `PageModel` of Razor Pages | `OnGet`, `OnPost` and public properties |
| a component of Blazor | a public property for each `[Parameter]` |
| a middleware | a public `InvokeAsync` |

Most of them have no interface at all, so [SNIP1003_InterfaceRequired](SNIP1003_InterfaceRequired.md) reports them too.
A pragma with the reason marks each class, and [the list of exceptions](SNIP1027_UnapprovedException.md) names its file:

```csharp
// ASP.NET Core calls each action by its public method.
#pragma warning disable SNIP1003_InterfaceRequired
#pragma warning disable SNIP1010_PublicMember
public sealed class OrderController : ControllerBase
```
