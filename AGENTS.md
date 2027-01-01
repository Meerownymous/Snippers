# Snippers

Design rules for C# as Roslyn analyzers, in two packages with the same assembly. The [README](README.md) shows how to
use them. A third package, `Snippers.Boilerplate`, has the code around a rule as sources, for anyone who writes rules.
Its [README](src/Snippers.Boilerplate/README.md) shows how.

## Rules of this repo

The general rules are in the maintainer's Home repo, which is private: `docs/naming.md`, `docs/csharp-design.md`,
`docs/writing.md` and `docs/workflow.md`. This file says what Snippers adds or does differently.

- Snippers is the general source of these rules. A rule never contains a word from a project that uses it.
- The rules stay on version 4.8.0 of Microsoft.CodeAnalysis.CSharp, the compiler of the .NET 8 SDK. With a newer
  version, they would no longer run on any older SDK.

### Exceptions of this repo

The code of this repo follows its own rules. It only breaks them if the compiler's API or the subject of the rules
requires it:

| Rule | What passes | Why |
| --- | --- | --- |
| `SNIP1003_InterfaceRequired` | `ConfigOptions` and `EditorConfigOptions` of the test helpers, with a pragma each | the compiler only takes options as its own base classes, which have no interface |
| `SNIP1021_Cast` | the cast in `SymbolInspection`, `OperationInspection` and `NodeInspection` | Roslyn passes each symbol, operation and node as its base |
| `SNIP4003_TypeWordComment`, `SNIP4004_TypeWordName` | `TypeWordCommentRule` and `TypeWordNameRule`, and the names of their tests | these rules are about the word type |
| `SNIP4010_EnvelopeName` | `RuleEnvelope` | Roslyn only recognizes a rule by its base class `DiagnosticAnalyzer`, which has no interface |
| `SNIP4001_InterfaceNoun` in `src`, listed in the `.editorconfig` | a class of `IFact` or `IScalar` without that noun | a fact is named after what is true, and a scalar after its value |

## Build and test

```bash
dotnet test
scripts/package-check
```

`package-check` packs all three packages and builds projects that reference them. For `Snippers.Boilerplate`, these are
the rule projects in `tests/RuleProjects`. If the check passes, you find the packages in `artifacts/`.

## Add a rule

An id is `SNIP`, four digits, an underscore and the name of the class without `Rule`: `SNIP1029_FieldCount` belongs to
`FieldCountRule`. The name of the page is the id.

The number 1032 stays unused. It belonged to a rule about use cases, which is now `ELV28_StoredRecord` of
[Eluvion.Snippers](https://github.com/Meerownymous/Eluvion).

To add a rule, you create four new files and change no existing one:

| File | What it contains |
| --- | --- |
| `src/Snippers/<Folder>/<Name>Rule.cs` | the rule, with its id, its message and its severity with Harsh |
| `tests/Snippers.Tests/<Folder>/<Name>RuleTests.cs` | what it reports and what passes |
| `docs/rules/<ID>.md` | its page, with the table of its severities |
| `tests/Breaches/<ID>.cs` | code that breaks it |

- Every rule warns with Tolerant, because `Snippers.globalconfig` sets the category that `RuleEnvelope` gives each one.
  Only `SNIP1027_UnapprovedException` is silent there.
- A rule reports a symbol at its `AuthoredLocation`. The compiler drops a report in a generated part of a class.
- The third row of the page's table is `| warning | error |`, or `| warning | warning |` for a rule that warns with
  Harsh. `SNIP1027_UnapprovedException` has `| silent | error |`. `package-check` checks that the rule has the severity
  from its page.
- `Rules_PassTheExamplesThatFollowThem` runs all rules on the code of every page, except the code under
  `// Breaks the rule`.
- All breach files compile together, so the types of each file have their own namespace.
- A library type in a breach, such as `Xunit.FactAttribute`, comes from `tests/LibraryStubs`. `package-check` packs it,
  so the breach gets the type from a package.

If a rule needs them, add these files as well:

| File | What it contains |
| --- | --- |
| `tests/Passes/<ID>.cs` | code that passes the rule in a real project, such as a class of a package |
| `tests/Passes/<ID>.editorconfig` | the options for that file only, one per line |
| `tests/Breaches/<ID>.editorconfig` | the options without which the rule wouldn't report its breach |

### What the rules share

If only one folder uses a part, it stays in that folder. If several folders use it, it is in `src/Snippers` itself. If
it helps any rule project, it is in `src/Snippers.Boilerplate`, and the package delivers it. Snippers and its tests
compile these files too, so there is no copy.

| Part | What it returns |
| --- | --- |
| `new AuthoredLocation(symbol, options)` | the place of a report, outside the generated files |
| `new AuthoredName(symbol)` | the name in the code, for a getter the name of its property |
| `new ListedNames(options, place, "snippers.empty_types")` | the names that a project lists under a key of its `.editorconfig` |
| `new IsOfTheCode(assembly, compilation, options)` | whether it belongs to a project of the code; false for a package and the SDK |
| `new CodeSymbols(compilation, options)` | everything that the projects of the code declare |
| `new IsTestProject(options)` | whether the checked project has tests |
| `new DeclaredSymbols(namespace)` | everything declared in a namespace and below it |
| `new IsTest(member)`, `new HoldsTests(type)` | whether xunit runs it, or one of its members |
| `new IsTestClass(type)` | whether the class has tests, inherits them or nests a class that has them |
| `new IsPubliclyVisible(symbol)`, `new IsDocumented(symbol)` | whether a caller sees it, and whether it has a doc comment |
| `new IsDocComment(trivia)` | whether it is a doc comment, even in a project without a documentation file |
| `new IsEnvelopeOf(type, contract)` | whether the class is the envelope of the interface |
| `new ImplementsByItself(type, contract)` | whether the class itself declares the interface, with any type arguments |
| `new OriginalMembers(member)` | the members it overrides, implements or completes |
| `new Lineage(type)` | a class and its base classes, nearest first |

- Each file of `src/Snippers.Boilerplate` names every `using` it needs and stays within C# 12, because a rule project
  compiles it with its own settings. Its folder `Testing` has the helpers for tests, and only test projects compile it.
- The pack puts three lines on top of each of these files, so no analyzer and no compiler warning reports them.
- An answer is an object that derives from `FactEnvelope` or `ScalarEnvelope<T>`, such as `IsTest` or `LineNumber`. Code
  asks it directly: `new IsTest(member).Holds()`.
- The key of an option begins with `snippers.` and is written in lowercase. The page of its rule explains it and has
  a line `snippers.<key> = …`, by which `SNIP1034_UnusableOption` knows the key.
- A test passes its options to `ReportedIds` or `ReportedDiagnostics` as the lines of an `.editorconfig`.
- A project without a documentation file treats `///` as an ordinary comment. In a test, use `DocumentationMode.None`
  for this case.
- `Snippers.targets` passes the names of the referenced projects to the rules, because a path doesn't show whether
  something is a package or a project.

## Publish

The maintainer tags a commit of `main` with the version, such as `0.1.0-preview.1`, and pushes the tag. That starts the
workflow `publish`, which repeats the tests and the check. NuGet accepts each version only once, so every release needs
a new tag.

It can take an hour until NuGet shows a new version. The workflow also attaches all three packages to the GitHub release
of the tag. Download them into a folder, and `dotnet restore -p:RestoreAdditionalProjectSources=<folder>` finds them
there.

Once NuGet shows a new version, set `SnippersInUse` in `src/Snippers/Snippers.csproj` to it. The repo is then checked
with its newest rules.

The workflow doesn't store a key, because nuget.org trusts it through a policy under Trusted Publishing. The policy
names the owner `Meerownymous`, the repository `Snippers` and the workflow file `publish.yml`. The repository secret
`NUGET_USER` contains the profile name of the nuget.org account that owns the policy.

## Texts

`scripts/prose-check` and the workflow `prose` check the form of a text. The workflow checks the title of each commit in
a pull request with `prose-check commit`, and skips the commits of its base. A sentence has twenty-five words at most.

| Text | Blocks | Limit |
| --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words |
| Issue title, pull request title | an order that begins with its verb | 15 words |
| Issue | `**Goal:**` in a line of its own, `## Why`, `## Today`, `## Done when` | 150 words |
| Pull request | `## Goal`, `## What`, `## Why`, `## Verified` | 150 words |
| README, page of a rule | text and code | 4 sentences in a row, 72 characters in a line of code |
