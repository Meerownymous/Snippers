# SNIP1034_UnusableOption: An option does something

| Tolerant | Harsh |
| --- | --- |
| warning | error |

If you misspell an option in the `.editorconfig`, its rule finds nothing. That looks like code without a mistake, so
nobody notices that the check never ran.

```ini
[*.cs]
# The rule for empty classes reads this key.
snippers.empty_types = Nothing
```

## What the rule reports

| Mistake | Example |
| --- | --- |
| a key that no rule reads | `snippers.empty_type`, without the last letter |
| a name with brackets, or with a namespace where only the name counts | `Shop.IUseCase`, `EntityBlueprint<>` |
| a namespace with a wildcard | `Shop.Entities.*` |
| other upper and lower case than in the code, for a boundary, a storing class or a namespace | `IUsecase` for `IUseCase` |
| boundary interfaces without a key for what is stored or for the name of the input, in a project that implements one for more than type parameters | only `snippers.boundary_interfaces` |

You see each mistake once, at the first file that the option belongs to.

## What the rule can't see

One `.editorconfig` often serves a whole solution. A name that is missing in one project may be in another one. So the
rule passes a name that it finds nowhere, such as `Shop.Entites`.

To prove your options, break the rule once: write code that it has to report, build, and remove it again.
