# Snippers

Snippers checks your C# code against a set of design rules while it compiles. If your code breaks a rule, you see it
right there, in the editor and in the build:

```text
Person.cs(7,21): SNIP1002_InterfaceCount: 'Person' implements 2
interfaces. Split it into one class for each interface, or let
one decorate the other.
```

The rules come in two packages. `Snippers.Tolerant` warns, and `Snippers.Harsh` fails the build.

## Tolerant shows what the rules find

As a developer, I want to see where my code breaks the rules, but it should still build.

```bash
dotnet add package Snippers.Tolerant --prerelease
```

Every rule warns. If you have an existing project, you can start here and work through its warnings.

## Harsh makes the code follow the rules

As a developer, I want the build to fail if I break a rule, before a colleague gets my code.

```bash
dotnet add package Snippers.Harsh --prerelease
```

A broken rule fails the build, and the few rules that need judgement only warn. The page of each rule tells you its
severity.

The build also fails if an analyzer doesn't load, because a rule that didn't run looks like a rule that found nothing.
This also happens with a broken analyzer from another package, because all analyzers share the codes CS8032, CS8033,
CS8034 and CS9057.

## An .editorconfig sets each rule of Tolerant

As a developer, I want to choose the severity of a single rule while I'm still cleaning up my code.

```ini
[*.cs]
# Breaking this rule fails the build.
dotnet_diagnostic.SNIP1002_InterfaceCount.severity = error
```

The severity can be `error`, `warning`, `suggestion` or `none`. You can also set all rules at once with one key. A line
for a single rule wins over it:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-Snippers.severity = none
```

The key for every analyzer, `dotnet_analyzer_diagnostic.severity`, doesn't change the warnings of Tolerant.

## Harsh only accepts exceptions from a list

As a maintainer, I want to approve each exception, so nobody can switch off a rule without asking me.

```text
# snippers.exceptions
SNIP1016_NullLiteral  Shop/ParsedOrder.cs  System.Text.Json answers null
```

A pragma works in a file that is in the list. Any other pragma fails the build, and so does a rule that `NoWarn` or an
`.editorconfig` sets below `error`. You can't approve a whole folder with one line. The page of the rule says what it
can't see:
[SNIP1027_UnapprovedException](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1027_UnapprovedException.md).

## Your project can add its own words

As a developer, I want a rule to know the words of my project, so I can leave it on for everything else.

```ini
[*.cs]
# Our shop names a rule after the fact it states: IsOverdue.
snippers.interfaces_without_noun = IRule
```

| Key | Rule | What it lists |
| --- | --- | --- |
| `snippers.interfaces_without_noun` | `SNIP4001_InterfaceNoun` | interfaces whose classes leave out the noun |
| `snippers.echoing_methods` | `SNIP4006_EchoingMethod` | methods that may be named after what they return |
| `snippers.interfaces_with_remarks` | `SNIP4008_OneSentenceComment` | interfaces whose remarks may be longer |
| `snippers.empty_types` | `SNIP1008_EmptyObject` | types that may be empty |
| `snippers.boundary_interfaces` | `SNIP1032_StoredRecord`, `SNIP1035_ForeignRecord` | interfaces of a use case, which no stored record may cross |
| `snippers.input_name` | `SNIP1035_ForeignRecord`, `SNIP1036_ScatteredPart`, `SNIP1037_SurplusNesting` | the name of what a use case takes |
| `snippers.union_types` | `SNIP1035_ForeignRecord`, `SNIP1036_ScatteredPart`, `SNIP1037_SurplusNesting` | your own unions, whose first case is the result |
| `snippers.storing_types` | `SNIP1032_StoredRecord` | generic classes whose arguments are stored |
| `snippers.stored_types` | `SNIP1032_StoredRecord` | stored records and classes, with or without their namespace |
| `snippers.stored_namespaces` | `SNIP1032_StoredRecord` | namespaces of stored records that other projects may name |
| `snippers.inner_namespaces` | `SNIP1032_StoredRecord`, `SNIP1033_InnerNamespace` | namespaces that only their own project may name |

A misspelled key fails the build with `SNIP1034_UnusableOption`.

## The rules about tests know xunit

As a developer, I don't want my test classes to break the rules that are meant for all other classes.

A test needs no interface, no doc comment and no short name. The rules recognize a test by the `[Fact]` or the
`[Theory]` of xunit. To them, a test of NUnit or MSTest looks like any other method, and `SNIP5001_TestClass` and
`SNIP5002_TestAssertion` ignore it. For such a test project, use Tolerant and switch off four rules:

```ini
[*.cs]
# A test class implements no interface, and its tests are public.
dotnet_diagnostic.SNIP1003_InterfaceRequired.severity = none
dotnet_diagnostic.SNIP1010_PublicMember.severity = none
# The name of a test class says what it tests.
dotnet_diagnostic.SNIP1014_PublicDocumentation.severity = none
# The name of a test is a sentence.
dotnet_diagnostic.SNIP4009_ShortName.severity = none
```

## A project uses one of the two packages

Both packages have the same rules with different severities. If a project had both, nobody could say which severity
counts. So the build fails and asks you to choose one.

```xml
<ItemGroup>
  <PackageReference
    Include="Snippers.Harsh"
    Version="0.1.0-preview.1"
    PrivateAssets="all" />
</ItemGroup>
```

The package only checks the project that references it. `PrivateAssets="all"` keeps it out of the packages that you
publish yourself, and `dotnet add package` adds that line for you. If you list `IncludeAssets`, include `build`, because
that is where the rules are.

---

## Rules

Each rule has a page with its reason, an example and its severities:
[docs/rules](https://github.com/Meerownymous/Snippers/tree/main/docs/rules). An id is a number and a short name, such as
`SNIP1002_InterfaceCount`. The first digit tells you its group:

| Ids | Group |
| --- | --- |
| `SNIP1001` to `SNIP1037` | types, null, casts, reflection, exceptions, records of a use case and options |
| `SNIP2001` to `SNIP2008` | layout |
| `SNIP3001` to `SNIP3004` | flow |
| `SNIP4001` to `SNIP4013` | names and doc comments |
| `SNIP5001_TestClass`, `SNIP5002_TestAssertion` | tests |

## Requirements

Snippers needs the SDK of .NET 8 or newer, and your project may target any framework. An older compiler can't run the
rules and tells you so with CS9057: Harsh fails the build, and Tolerant warns.
