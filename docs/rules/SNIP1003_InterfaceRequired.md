# SNIP1003_InterfaceRequired: A class implements an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A caller that knows only the interface takes any class that implements it. If we want to keep posts in a database in
place of files, we hand over another class. A class without an interface can only be replaced by changing its callers.

```csharp
// Breaks the rule
public sealed class FilePosts(string folder)
{
    public string[] Titles() => Directory.GetFiles(folder);
}

// Follows it: a caller takes IPosts and never learns of the files
public sealed class FilePosts(string folder) : IPosts
{
    public string[] Titles() => Directory.GetFiles(folder);
}
```

The rule holds for a struct too, and for a record with a method, an operator or a property with a body.

## Which interface to take

One interface for each class would leave a reader as many names to learn as there are classes. So a new interface comes
last. Four questions lead to it, in this order, and the first yes ends them.

### A function answers one question of one place

Does one place alone ask one question? Then it takes a function, and nobody has to learn an interface for it:

```csharp
// Follows it: when a post is late is one question, asked here alone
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

If the answer takes more code, the caller hands over a method of a class of its own.

### An interface of the code comes next

Does an interface of the code fit the class, and tell a reader what sets it apart from the others? Then the class takes
it. Posts kept in a database are an `IPosts`, beside `FilePosts`:

```csharp
// Follows it: the IPosts that stands, in another form
public sealed class DatabasePosts(string connection) : IPosts
{
    public string[] Titles() =>
        new PostsTable(connection)
            .Titles();
}
```

### A contract of .NET or of a package follows

Does .NET, or a package in use, have a contract for it? Then the class takes that one, and the ready classes for it fit
too. It serves where its words fit the object: variables read by their name are an
`IReadOnlyDictionary<string, string>`. A collection is a list of things, never a box that may hold one. A class whose
one interface is a collection of .NET passes the rule:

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

Does the class bring a concept that several places take, and that has two more forms? Then a new interface names it, and
gives the code its structure:

| Concept | Its forms | No form of it |
| --- | --- | --- |
| `IPosts` | posts in files, in a database, in memory | an envelope that passes the behaviour on |

Of the concepts that come to mind, the best one wins. If no question gets a yes, the work belongs into a class that
stands.

## Contracts of .NET count for nothing

`IEquatable<T>`, `IComparable<T>` and the other contracts that [SNIP1002_InterfaceCount](SNIP1002_InterfaceCount.md)
lists say nothing about a role. A class with one of these alone is reported, and one with a collection such as
`IEnumerable<T>` passes. `IDisposable` and `IAsyncDisposable` alone pass, as the next section says.

## What passes

- A record that only carries values
- A class whose base class brings the interface, such as an exception
- A class with tests of xunit, its own or inherited ones, and a class that nests such classes
- An attribute, a `ref struct` and the class that starts the program, for the language sets their shape
- An analyzer and a suppressor of Roslyn, for the compiler knows them by the base class `DiagnosticAnalyzer` alone
- A class or a struct whose only interfaces are `IDisposable` and `IAsyncDisposable`, for its role is a stretch that a
  `using` ends
- A class over an abstract class of .NET such as `Stream` or `JsonConverter<T>`, through abstract classes alone, for
  .NET knows it by that class

## Disposable alone

Only the interfaces of our own classes make a class disposable alone. A base class of a library, such as `Hub` of
SignalR, brings `IDisposable` beside the role that its framework knows the class by.

## An abstract class of .NET

An abstract class of .NET lies in a library of the runtime, signed with one of these keys:

| Token of the key | What it signs |
| --- | --- |
| `7cec85d7bea7798e` | `System.Private.CoreLib`, which holds `Object` and `Stream` |
| `b03f5f7f11d50a3a` | most libraries of the runtime, such as `System.Runtime` and `System.Linq.Expressions` |
| `cc7b13ffcd2ddd51` | `netstandard` and the libraries that ship as packages too, such as `System.Text.Json` |
| `b77a5c561934e089` | `mscorlib`, `System` and `System.Core`, which .NET Framework began with |

Our own abstract class has none of these keys, in a namespace `System` too. A class of a concrete class such as
`MemoryStream` stays reported, for that class does the work by itself. ASP.NET Core and Roslyn sign with keys of their
own, so a class of `ControllerBase` or of `CSharpSyntaxWalker` stays reported.

## A framework that asks for a base class

Some frameworks know a class by its base class or by a method of a certain name, and offer no interface:

- A controller of ASP.NET Core derives from `ControllerBase`, and a hub of SignalR from `Hub`. A hub stays reported,
  for the `IDisposable` that `Hub` brings is no interface of ours.
- A middleware has a public `InvokeAsync`.

The framework calls the public methods of such a class, so [SNIP1010_PublicMember](SNIP1010_PublicMember.md) reports
each of them too. A pragma with the reason marks each class, and [the list of
exceptions](SNIP1027_UnapprovedException.md) names its file:

```csharp
// SignalR knows a hub by its base class alone.
#pragma warning disable SNIP1003_InterfaceRequired
#pragma warning disable SNIP1010_PublicMember
public sealed class ChatHub : Hub
```
