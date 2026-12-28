# Snippers

Snippers holds C# code to a set of design rules while it compiles. A breach shows where it is written, in the editor
and in the build:

```text
Person.cs(7,21): SNIP1002_InterfaceCount: 'Person' implements 2
interfaces. Split it into one class for each interface, or let
one decorate the other.
```

The rules come as two packages. `Snippers.Tolerant` warns, and `Snippers.Harsh` fails the build.

## Tolerant shows what the rules find

As a developer, I want to see where my code leaves the rules while it still builds.

```bash
dotnet add package Snippers.Tolerant --prerelease
```

Every rule warns. An existing project can start here and work through its warnings.

## Harsh keeps the code to the rules

As a developer, I want a breach to stop the build before it reaches a colleague.

```bash
dotnet add package Snippers.Harsh --prerelease
```

A rule fails the build, and the few that ask for judgement only warn. The page of a rule names its severity.

An analyzer that does not load fails the build too, for a rule that did not run looks like code without a breach. This
holds for a broken analyzer of another package as well, since all share the codes CS8032, CS8033, CS8034 and CS9057.

## An .editorconfig sets each rule of Tolerant

As a developer, I want to choose the severity of a single rule while I bring my code to the rules.

```ini
[*.cs]
# A breach of this rule fails the build.
dotnet_diagnostic.SNIP1002_InterfaceCount.severity = error
```

The severity can be `error`, `warning`, `suggestion` or `none`. One key sets all rules at once, and a line for a single
rule wins over it:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-Snippers.severity = none
```

The key for every analyzer, `dotnet_analyzer_diagnostic.severity`, leaves Tolerant at its warnings.

## Harsh takes an exception from a list alone

As a maintainer, I want to approve each exception, so that no rule is off without my word.

```text
# snippers.exceptions
SNIP1016_NullLiteral  Shop/ParsedOrder.cs  System.Text.Json answers null
```

A pragma holds in a file that the list names. Any other one fails the build, and so does a rule that `NoWarn` or an
`.editorconfig` sets below `error`. No line covers a folder. What the rule cannot see is on its page:
[SNIP1027_UnapprovedException](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1027_UnapprovedException.md).

## A project names its own words

As a developer, I want a rule to know the words of my project, so it stays on for all the rest.

```ini
[*.cs]
# A rule of our shop is named for the fact it states: IsOverdue.
snippers.interfaces_without_noun = IRule
```

| Key | Rule | What it lists |
| --- | --- | --- |
| `snippers.interfaces_without_noun` | `SNIP4001_InterfaceNoun` | interfaces whose classes leave their noun out |
| `snippers.echoing_methods` | `SNIP4006_EchoingMethod` | methods that may be named for what they give back |
| `snippers.interfaces_with_remarks` | `SNIP4008_OneSentenceComment` | interfaces whose remarks may be longer |
| `snippers.empty_types` | `SNIP1008_EmptyObject` | types that may be empty |

## The rules about tests know xunit

As a developer, I want my test classes to pass the rules for all other classes.

A test needs no interface, no doc comment and no short name. The rules know one by the `[Fact]` or the `[Theory]` of
xunit. A test of NUnit or MSTest looks like any other method to them, and `SNIP5001_TestClass` and
`SNIP5002_TestAssertion` pass over it.
Such a test project takes Tolerant and switches four rules off:

```ini
[*.cs]
# A test class implements no interface, and its tests are public.
dotnet_diagnostic.SNIP1003_InterfaceRequired.severity = none
dotnet_diagnostic.SNIP1010_PublicMember.severity = none
# The name of a test class says what it holds to.
dotnet_diagnostic.SNIP1014_PublicDocumentation.severity = none
# The name of a test is a sentence.
dotnet_diagnostic.SNIP4009_ShortName.severity = none
```

## A project takes one of the two

Both packages hold the same rules at different severities. With both in one project, nothing would say which severity
counts. The build fails and asks to choose one.

```xml
<ItemGroup>
  <PackageReference
    Include="Snippers.Harsh"
    Version="0.1.0-preview.1"
    PrivateAssets="all" />
</ItemGroup>
```

The package serves the project that references it. `PrivateAssets="all"` keeps it out of the packages that you publish
yourself, and `dotnet add package` adds that line for you. Where you list `IncludeAssets`, name `build` among them, for
the rules lie there.

---

## Rules

Each rule has a page with its reason, an example and its severities:
[docs/rules](https://github.com/Meerownymous/Snippers/tree/main/docs/rules). An id is a number and a short name, such as
`SNIP1002_InterfaceCount`. The first digit names its group:

| Ids | Group |
| --- | --- |
| `SNIP1001` to `SNIP1031` | types, null, casts, reflection and exceptions |
| `SNIP2001` to `SNIP2006` | layout |
| `SNIP3001` to `SNIP3004` | flow |
| `SNIP4001` to `SNIP4013` | names and doc comments |
| `SNIP5001_TestClass`, `SNIP5002_TestAssertion` | tests |

## Requirements

Snippers needs the SDK of .NET 8 or newer, and your project may target any framework. An older compiler cannot run the
rules and says so with CS9057: Harsh fails the build, and Tolerant warns.
