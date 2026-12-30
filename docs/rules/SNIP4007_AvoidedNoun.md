# SNIP4007_AvoidedNoun: Nothing is named Handler, Producer, Factory, Manager, Service or Helper

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a name to say what an object is. These words only say that it does something, and the reader still has to ask
what. The name of its interface has the answer, and a word in front says what is special about it.

```csharp
// Breaks the rule
public sealed class PaymentHandler : IPayment { }

// Follows it
public sealed class RetryingPayment : IPayment { }
```

The rule checks the end of the name of each class, struct, record, interface, enumeration and delegate. The delegate of
an event may end in `EventHandler`, because .NET asks for it.
