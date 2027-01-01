# Snippers.Boilerplate

With this package, you write a Roslyn analyzer for C# in one expression. You say what it reports, and the package brings
the code around it:

```csharp
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Shop.Rules;

/// <summary>Rule that reports a class named Manager.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ManagerNameRule() : RuleEnvelope(
    "SHOP1_ManagerName",
    "A class is named for what it is",
    "'{0}' manages everything. Name what it is.",
    DiagnosticSeverity.Warning,
    new SymbolInspection<INamedTypeSymbol>(
        (context, symbol, descriptor) =>
        {
            if (symbol.Name.EndsWith("Manager"))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(symbol, context.Options)
                            .Value(),
                        symbol.Name
                    )
                );
        },
        SymbolKind.NamedType
    )
);
```

The rule skips generated code, runs concurrently and links its own page.

## Your rule project compiles the sources

The package has C# files and no assembly. Your project compiles them into its own assembly, so the users of your rules
get no dependency. Two rule packages then never need the same assembly in different versions.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
  </PropertyGroup>

  <PropertyGroup>
    <SnippersRuleCategory>Shop</SnippersRuleCategory>
    <SnippersRulePage>https://example.com/{id}.md</SnippersRulePage>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference
      Include="Microsoft.CodeAnalysis.CSharp"
      Version="4.8.0"
      PrivateAssets="all" />
    <PackageReference
      Include="Snippers.Boilerplate"
      Version="0.1.0-preview.14"
      PrivateAssets="all" />
  </ItemGroup>

</Project>
```

| Property | What it sets |
| --- | --- |
| `SnippersRuleCategory` | the category of all your rules, by which an `.editorconfig` sets them together |
| `SnippersRulePage` | the address of a rule's page, where `{id}` stands for the id of the rule |

Without them, the build fails with `SNIP0003`. If a rule needs a category or a page of its own, give `RuleEnvelope` a
`DiagnosticDescriptor` and the function `Begin` of the inspection.

The sources need C# 12, and a project that sets no `LangVersion` gets the latest one. They compile with any setting for
nullable and for implicit usings, and neither an analyzer nor the compiler warns about them.

## These parts read the code

| Part | What it is |
| --- | --- |
| `SymbolInspection`, `OperationInspection`, `NodeInspection` | a look at each symbol, operation or syntax node of a kind |
| `JoinedInspection` | several inspections as one |
| `new AuthoredLocation(symbol, options)` | the place of a report, outside the generated files |
| `new ListedNames(options, place, "shop.allowed_names")` | the names that a project lists under a key of its `.editorconfig` |
| `new IsGenerated(file, options)` | whether the file is generated |
| `new IsOfTheCode(assembly, compilation, options)` | whether it belongs to a project of the code; false for a package and the SDK |
| `new CodeSymbols(compilation, options)` | everything that the projects of the code declare |
| `new DeclaredSymbols(container)` | everything declared in a namespace and below it |
| `new NamedNamespaces(root, "Shop.Orders")` | the namespace with this name, or nothing |
| `new NamedParts(symbol)` | a symbol with its elements and generic arguments |
| `new Lineage(symbol)` | a class and its base classes, nearest first |
| `new IsUnion(symbol)` | whether it is a `OneOf` |
| `new IsTestProject(options)` | whether the project has tests |

Derive your own answers from `FactEnvelope` and `ScalarEnvelope<T>`. If `Snippers.Harsh` checks your rules, add a line to
your `.editorconfig`, because such a class is named after its answer:

```ini
[*.cs]
snippers.interfaces_without_noun = IFact, IScalar
```

Three parts read a property of the checked project: `IsOfTheCode` and `CodeSymbols` read `SnippersProjects`, and
`IsTestProject` reads the one of its name. Your rule package has to pass them on in its `.targets` file, as
[Snippers.targets](https://github.com/Meerownymous/Snippers/blob/main/src/Snippers/Snippers.targets) does. Without
them, only the checked project counts as code, and none counts as a test project.

## A test project gets the test helpers

Reference the package in your test project too. It sees the property `IsTestProject`, which `Microsoft.NET.Test.Sdk`
sets, and brings the test helpers instead. Your test project also needs `Microsoft.CodeAnalysis.CSharp`.

```csharp
using Shop.Rules;
using Snippers.Boilerplate.Testing;
using Xunit;

public sealed class ManagerNameRuleTests
{
    [Fact]
    public void Rule_ReportsManager() =>
        Assert.Equal<string>(
            ["SHOP1_ManagerName"],
            new ReportedIds(
                new ManagerNameRule(),
                "public class OrderManager { }"
            )
        );
}
```

`ReportedDiagnostics` returns the whole diagnostics. Both helpers also report the errors of the compiler, and both take
the lines of an `.editorconfig` as their last text. `SnippetDeclarations` returns what a piece of code declares, for a
test of your own facts.

## Two rule projects in one test project

Two rule projects can have different versions of this package, and one build can run both. If a test project references
both and names a class of this package, the compiler reports `CS0433`, because each assembly has that class. Give one
reference an alias:

```xml
<ProjectReference
  Include="../Shop.Rules/Shop.Rules.csproj"
  Aliases="global,shop" />
```

With `extern alias shop;` at the top of the file, `shop::Snippers.Boilerplate.IFact` is the one of your shop.

If a rule project references another one, the compiler reports `CS0436` as a warning and takes the class of the project
itself. That is the right one, so you can turn the warning off with `NoWarn`.
