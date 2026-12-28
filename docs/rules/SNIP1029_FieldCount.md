# SNIP1029_FieldCount: A class has at most four private fields

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to take in what an object is made of at a glance. A class with many fields mostly does two jobs, and each job
uses a part of them.

```csharp
// Breaks the rule
public sealed class DownloadReport : IReport
{
    private readonly int postCount = 1;
    private readonly int imageCount = 2;
    private readonly int videoCount = 3;
    private readonly int downloadMb = 4;
    private readonly int outputMb = 5;
}

// Follows it
public sealed class DownloadReport(
    IContents contents,
    IEstimate estimate
) : IReport { }
```

Fields that belong together become an object of their own. Names that share a word show where: `downloadMb` and
`outputMb` are one estimate.

## What passes

- A `const`, and a parameter of a primary constructor
- What a source generator adds to a `partial` class
- A test class of xunit, for [SNIP5001_TestClass](SNIP5001_TestClass.md) reports its fields
