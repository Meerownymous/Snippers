# SNIP3002_SingleUseLocal: A local that is read once is written where it is read

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a value where it is used. If a local is only read once, we have to remember one more name while we read
the code in between. Then we have to jump back to its line.

```csharp
// Breaks the rule
var tax = net * 0.2m;
return net + tax;

// Follows it
return net + net * 0.2m;
```

The code between the two doesn't matter:

```csharp
// Breaks the rule
var limit = 12;
Show(order);
Save(order);
return order.Total > limit;

// Follows it
Show(order);
Save(order);
return order.Total > 12;
```

The rule reports each value that stays the same until it is read:

| What | Example |
| --- | --- |
| a constant, also in a loop or a lambda | `12` |
| a variable that isn't assigned again | `net + 1` |
| a property that is set once | `wish.FirstDay` of a record |
| a method of the same file that changes nothing and reads nothing that changes | `HasDays(wish)` |
| a new object of one of your classes, or an empty collection | `new Invoice(order)` |

It reports any other value if nothing runs between the two that could change it.

## What passes

A local stays if its value can't move:

| What | Example |
| --- | --- |
| a local that is read twice, assigned again or passed by `ref` | `total += tax` |
| a `const`, and a declaration with `using` | `using var file = …` |
| a place that runs several times or later, except for a constant | a loop, a lambda, a query |
| a value that the code in between could change | `var count = orders.Count; orders.Clear();` |
| an `await` both in the value and where it is read | `first + await second` |
| a value that the declaration converts | `object total = 36`, a lambda |
| a place that needs a name | `nameof(total)` |
| a text that would end up inside another one | `$"{text}"` |
| code in an `#if` of another build that names the local | `#if DEBUG` |

It also stays if the program would do something else without it. A call or a construction would run at another time, or
not at all:

```csharp
// The watch has to start before the count.
var watch = Stopwatch.StartNew();
return (orders.Count(), watch.Elapsed);
```

```csharp
// The post has to be removed, no matter who asks.
var removed = posts.Remove(draft);
return isAdmin && removed;
```

```csharp
// The constructor creates the file that we look for.
var stream = new FileStream(path, FileMode.Create);
return (File.Exists(path), stream);
```

A call that takes a variable by `ref` or `out` may change it, so a local keeps the value from before:

```csharp
// The call changes the position.
var start = position;
return (Skipped(text, ref position), start);
```

## What the rule can't see

In three cases, removing the local can still change what a program does, so look twice at them:

| What | Example |
| --- | --- |
| a property that is read before the value's own call | `var removed = posts.Remove(1); return (posts.Count, removed);` |
| a constructor in your code that does more than store its values | `new Lease(path)`, which creates a file |
| a local function that assigns the variable | `var start = position; return (Moved(), start);` |
