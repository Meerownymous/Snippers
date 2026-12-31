# SNIP1013_InterfaceMethodCount: An interface has at most five methods

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A class has to implement every method of its interface, and a reader has to know them all. If there are many, most
callers only use a few, and even a small class for a test gets long. So an interface has five methods at most.

```csharp
// Breaks the rule
public interface IOrders
{
    Order Order(Guid id);
    Order[] Open();
    Order[] Paid();
    Order[] Overdue();
    void Save(Order order);
    void Remove(Guid id);
}

// Follows it: one method takes what to look for
public interface IOrders
{
    Order Order(Guid id);
    Order[] Matching(OrderFilter filter);
    void Save(Order order);
    void Remove(Guid id);
}
```

You can also split the interface by its callers, such as those that read and those that change something. Each overload
counts as a separate method.

## What passes

- Properties and events, which don't count here
- A class with any number of methods
