# SNIP1024_NullForgiving: No ! hides a null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to warn us about every null that may come. A `!` after a value silences that warning, and the null
then fails when the program runs.

```csharp
// Breaks the rule
public string Title(Post? post) =>
    post!.Title;

// Follows it
public string Title(OneOf<Post, NoPost> answer) =>
    answer.Match(post => post.Title, _ => "Untitled");
```

If a library gives you a null, replace it in one expression. [SNIP1016_NullLiteral](SNIP1016_NullLiteral.md) shows how.

A `!` in front of a condition and a `!=` are different operators, and they pass.
