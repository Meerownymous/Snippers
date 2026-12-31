# SNIP1029_FieldCount: A class has at most four private fields

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see at a glance what an object is made of. A class with many fields usually does two jobs, and each job only
uses some of the fields.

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

Put fields that belong together into a separate object. If their names share a word, that is a good hint: `downloadMb`
and `outputMb` are one estimate.

## What passes

- A `const`, and a parameter of a primary constructor
- What a source generator adds to a `partial` class
- An xunit test class, because [SNIP5001_TestClass](SNIP5001_TestClass.md) reports its fields
