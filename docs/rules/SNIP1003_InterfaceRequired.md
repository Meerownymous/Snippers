# SNIP1003_InterfaceRequired: A class implements an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A caller that only knows the interface works with any class that implements it. If we want to keep posts in a database
instead of files, we pass in another class. If a class has no interface, you can only replace it by changing its
callers.

```csharp
// Breaks the rule
public sealed class FilePosts(string folder)
{
    public string[] Titles() => Directory.GetFiles(folder);
}

// Follows it: a caller only sees IPosts, and no files
public sealed class FilePosts(string folder) : IPosts
{
    public string[] Titles() => Directory.GetFiles(folder);
}
```

The rule also applies to a struct, and to a record with a method, an operator or a property with a body.

## Which interface to take

If every class had its own interface, a reader would have to learn as many extra names as there are classes. So a new
interface is the last choice. Ask these four questions in this order, and stop at the first yes.

### A function is enough for one question in one place

Is there only one place that asks, and does it only ask one question? Then it takes a function, and nobody has to learn
an interface for it:

```csharp
// Follows it: only this class asks whether a post is late
public sealed class LatePosts(
    IPosts posts, Func<string, bool> isLate
) : IPosts
{
    public string[] Titles() =>
        posts.Titles()
            .Where(isLate)
            .ToArray();
}
```

If the answer takes more code, put it into a method of its own class, and let the caller pass that method.

### An interface you already have comes next

Does an interface in your code fit the class, and does it tell a reader how the class differs from the others? Then use
it. Posts in a database are an `IPosts`, just like `FilePosts`:

```csharp
// Follows it: another form of the IPosts we already have
public sealed class DatabasePosts(string connection) : IPosts
{
    public string[] Titles() =>
        new PostsTable(connection)
            .Titles();
}
```

### Then comes a contract of .NET or of a package

Does .NET, or a package you already use, have a contract for it? Then use that one, and the existing classes for it work
with yours too. Its words have to fit your object: variables that you read by name are an
`IReadOnlyDictionary<string, string>`. A collection is a list of things, and never a box that may hold one. A class
passes the rule if its only interface is a collection of .NET:

```csharp
using System.Collections;
using System.Collections.Generic;

// Follows it: the titles are a list of things
public sealed class Titles(string folder) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        Directory.EnumerateFiles(folder)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

### A new interface names a new concept

Does the class introduce a concept that several places use, and that has two more forms? Then create a new interface for
it. It gives your code its structure:

| Concept | Its forms | Doesn't count as a form |
| --- | --- | --- |
| `IPosts` | posts in files, in a database, in memory | an envelope that only passes the calls on |

If you can think of several concepts, take the best one. If you answered every question with no, the work belongs in a
class that already exists.

## Contracts of .NET don't count

`IEquatable<T>`, `IComparable<T>` and the other contracts listed in
[SNIP1002_InterfaceCount](SNIP1002_InterfaceCount.md) say nothing about a role. If a class only has one of these, the
rule reports it. A class with a collection such as `IEnumerable<T>` passes. A class that only has `IDisposable` or
`IAsyncDisposable` passes too, as the next section says.

## What passes

- A record that only has values
- A class that gets its interface from its base class, such as an exception
- A class with xunit tests, its own or inherited ones, and a class that nests such classes
- An attribute, a `ref struct` and the class that starts the program, because the language dictates their shape
- A Roslyn analyzer or suppressor, because the compiler only recognizes them by the base class `DiagnosticAnalyzer`
- A class or a struct whose only interfaces are `IDisposable` and `IAsyncDisposable`, because its role is to last until
  its `using` ends
- A class that derives from an abstract class of .NET such as `Stream` or `JsonConverter<T>`, because .NET knows it by
  that class. Every class in between has to be abstract too.

## Only disposable

This exception only looks at interfaces that your own classes declare. A base class from a library, such as `Hub` of
SignalR, also brings `IDisposable`, but its framework knows the class by another role. The rule still reports such a
class.

## An abstract class of .NET

The rule recognizes an abstract class of .NET by its library. The library belongs to the runtime and is signed with one
of these keys:

| Token of the key | What it signs |
| --- | --- |
| `7cec85d7bea7798e` | `System.Private.CoreLib`, which contains `Object` and `Stream` |
| `b03f5f7f11d50a3a` | most libraries of the runtime, such as `System.Runtime` and `System.Linq.Expressions` |
| `cc7b13ffcd2ddd51` | `netstandard` and the libraries that also ship as packages, such as `System.Text.Json` |
| `b77a5c561934e089` | `mscorlib`, `System` and `System.Core`, the first libraries of .NET Framework |

Your own abstract class has none of these keys, even if its namespace is `System`. The rule still reports a class that
derives from a concrete class such as `MemoryStream`, because that class already does the work itself. ASP.NET Core and
Roslyn sign with their own keys, so the rule also reports a class that derives from `ControllerBase` or
`CSharpSyntaxWalker`.

## A framework that asks for a base class

Some frameworks recognize a class by its base class or by a method with a certain name, and offer no interface:

- A controller of ASP.NET Core derives from `ControllerBase`, and a hub of SignalR from `Hub`. The rule still reports a
  hub, because its `IDisposable` comes from `Hub` and isn't declared by our class.
- A middleware has a public `InvokeAsync`.

The framework calls the public methods of such a class, so [SNIP1010_PublicMember](SNIP1010_PublicMember.md) reports
each of them too. Mark each class with a pragma and a comment that gives the reason, and add its file to
[the list of exceptions](SNIP1027_UnapprovedException.md):

```csharp
// SignalR only recognizes a hub by its base class.
#pragma warning disable SNIP1003_InterfaceRequired
#pragma warning disable SNIP1010_PublicMember
public sealed class ChatHub : Hub
```
