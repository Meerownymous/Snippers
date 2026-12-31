# SNIP1006_MarkerInterface: An interface declares members

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An empty interface is only a label for a class. A caller that takes it can't ask it anything, and has to find out which
class is behind it. We want a caller to work with the object it gets.

```csharp
// Breaks the rule
public interface IPayment { }

// Follows it: every payment can be run
public interface IPayment
{
    void Run();
}
```

The rule also reports an interface that only has constants, static fields or nested classes. You still can't ask such an
object anything.

## What passes

An interface that declares at least one method, property or event itself.
[SNIP1010_PublicMember](SNIP1010_PublicMember.md) reports the property.
