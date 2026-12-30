# SNIP1014_PublicDocumentation: A public type carries a doc comment

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to understand a type without opening a second file. One sentence says what it is and how it behaves.

```csharp
// Breaks the rule
public sealed class RamPosts : IPosts { }

// Follows it
/// <summary>Posts that live as long as the process.</summary>
public sealed class RamPosts : IPosts { }
```

The rule asks for a comment on a class, a struct, a record, an interface, an enum and a delegate. A type counts as
public if everything around it is public too. The rule also works in a project without a documentation file.

## What passes

| What | Why |
| --- | --- |
| a type with an `<inheritdoc/>` | it is a doc comment |
| a partial type with a comment on one part | a reader finds it there |
| an xunit test class, even if it only inherits its tests or nests test classes | its name says what it tests |
| the `Program` of top-level statements | nobody declared it; `public partial class Program` does |
