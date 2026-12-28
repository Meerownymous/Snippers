# Snippers

Design rules for C# as Roslyn analyzers, in two packages with one assembly. The [README](README.md) shows them in use.

## Rules of this repo

The general rules live in the maintainer's Home repo, which is private: `docs/naming.md`, `docs/csharp-design.md`,
`docs/writing.md` and `docs/workflow.md`. This file names what Snippers adds or does differently.

- Snippers is the general source of these rules. A rule names no word of a project that uses it.
- The rules stay on version 4.8.0 of Microsoft.CodeAnalysis.CSharp, the compiler of the .NET 8 SDK. A newer version
  shuts out every older SDK.

### Exceptions of this repo

The code of this repo follows the rules it holds others to. It leaves them where the compiler's API or the subject of
the rules asks for it:

| Rule | What passes | Why |
| --- | --- | --- |
| `SNIP1003_InterfaceRequired` | `ConfigOptions` and `EditorConfigOptions` of the tests, with a pragma each | the compiler takes options only as its own base classes, which have no interface |
| `SNIP1021_Cast` | the cast in `SymbolInspection`, `OperationInspection` and `NodeInspection` | Roslyn hands over each symbol, operation and node as its base |
| `SNIP4003_TypeWordComment`, `SNIP4004_TypeWordName` | `TypeWordCommentRule` and `TypeWordNameRule`, and the names of their tests | these rules are about the word type |
| `SNIP4010_EnvelopeName` | `RuleEnvelope` | Roslyn knows a rule by its base class `DiagnosticAnalyzer` alone, which has no interface |
| `SNIP4001_InterfaceNoun` in `src`, listed in the `.editorconfig` | a class of `IFact` or `IScalar` without that noun | a fact is named for what holds, and a scalar for its value |

## Build and test

```bash
dotnet test
scripts/package-check
```

`package-check` packs both packages and builds projects that reference them. The packages it has proven end up in
`artifacts/`.

## Add a rule

An id is `SNIP`, four digits and the name of the class without `Rule`: `SNIP1029_FieldCount` belongs to `FieldCountRule`.
The name of the page is the id.

A rule is four new files, and no standing file changes:

| File | What it holds |
| --- | --- |
| `src/Snippers/<Folder>/<Name>Rule.cs` | the rule, with its id, its message and its severity with Harsh |
| `tests/Snippers.Tests/<Folder>/<Name>RuleTests.cs` | what it reports and what it passes |
| `docs/rules/<ID>.md` | its page, with the table of its severities |
| `tests/Breaches/<ID>.cs` | code that breaks it |

- Every rule warns with Tolerant, for `Snippers.globalconfig` sets the category that `RuleEnvelope` gives each one.
  `SNIP1027_UnapprovedException` alone is silent there.
- A rule reports a symbol at its `AuthoredLocation`. The compiler drops a report in a generated part of a class.
- The third row of the page's table reads `| warning | error |`, or `| warning | warning |` for a rule that warns with
  Harsh. `SNIP1027_UnapprovedException` has `| silent | error |`. `package-check` holds the rule to it.
- `Rules_PassTheExamplesThatFollowThem` holds the code of every page to all rules, less what stands under
  `// Breaks the rule`.
- All breach files compile together, so the types of each have a namespace of their own.
- A library type in a breach, such as `Xunit.FactAttribute`, comes from `tests/LibraryStubs`. `package-check` packs it,
  so the breach meets the type in a package.

A fifth and a sixth file are there for a rule that needs them:

| File | What it holds |
| --- | --- |
| `tests/Passes/<ID>.cs` | code that the rule passes in a real project, such as a class of a package |
| `tests/Passes/<ID>.editorconfig` | the options for that file alone, one line for each |

### What the rules share

A part that serves several folders lies in `src/Snippers` itself. A part of one folder stays in it.

| Part | What it gives |
| --- | --- |
| `new AuthoredLocation(symbol, options)` | the place of a report, outside the generated files |
| `new ListedNames(options, place, "snippers.empty_types")` | the names that a project lists under a key of its `.editorconfig` |
| `new IsOfTheCode(assembly, compilation, options)` | whether a project of the code holds it, and no package or SDK |
| `new IsTest(member)`, `new HoldsTests(type)` | whether xunit runs it, or one of its members |
| `new IsTestClass(type)` | whether the class has tests, inherits them or nests a class that has them |
| `new IsPubliclyVisible(symbol)`, `new IsDocumented(symbol)` | whether a caller sees it, and whether it has a doc comment |
| `new IsDocComment(trivia)` | whether it is a doc comment, in a project without a documentation file too |
| `new IsEnvelopeOf(type, contract)` | whether the class is the envelope of the interface |
| `new ImplementsByItself(type, contract)` | whether the class itself declares the interface, whatever its type arguments |
| `new OriginalMembers(member)` | the members it overrides, implements or completes |
| `new Lineage(type)` | a class and its base classes, nearest first |

- An answer is an object that wears `FactEnvelope` or `ScalarEnvelope<T>`, such as `IsTest` or `LineNumber`. Code asks it
  directly: `new IsTest(member).Holds()`.
- An option's key begins with `snippers.` and is written in small letters. The page of its rule explains it.
- A test hands its options to `ReportedIds` or `ReportedDiagnostics` as the lines of an `.editorconfig`.
- A project without a documentation file reads `///` as an ordinary comment. `DocumentationMode.None` shows it to a test.
- `Snippers.targets` hands the rules the names of the referenced projects, for a path tells no package from a project.

## Publish

The maintainer tags a commit of `main` with the version, such as `0.1.0-preview.1`, and pushes the tag. That starts the
workflow `publish`, which repeats the tests and the check. NuGet takes each version once, so every release needs a new
tag.

NuGet can take an hour to show a new version. The workflow also attaches both packages to the GitHub release of the tag.
Download them into a folder, and `dotnet restore -p:RestoreAdditionalProjectSources=<folder>` finds them there.

Once NuGet shows a new version, raise `SnippersInUse` in `src/Snippers/Snippers.csproj` to it, so the repo is held to
its newest rules. Until then the last version published is `Strictify.Harsh`. It checks `src` by its own names: the
pragmas there, `strictify.exceptions` and the key `strictify.interfaces_without_noun` in `.editorconfig`.

The workflow stores no key, for nuget.org trusts it through a policy under Trusted Publishing. The policy names the
owner `Meerownymous`, the repository `Snippers` and the workflow file `publish.yml`. The repository secret `NUGET_USER`
holds the profile name of the nuget.org account that owns the policy.

## Texts

`scripts/prose-check` and the workflow `prose` hold a text to its form. The workflow holds the title of each commit
that a pull request brings with `prose-check commit`, and leaves the commits of its base alone. A sentence has
twenty-five words at most.

| Text | Blocks | Limit |
| --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words |
| Issue title, pull request title | an order that begins with its verb | 15 words |
| Issue | `**Goal:**` in a line of its own, `## Why`, `## Today`, `## Done when` | 150 words |
| Pull request | `## What`, `## Why`, `## Verified` | 120 words |
| README, page of a rule | text and code | 4 sentences in a row, 72 characters in a line of code |
