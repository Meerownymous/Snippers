# SNIP1018_Reflection: Reflection reads types only

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to check every call. A call through reflection has the name of its member in a string. If somebody
renames the member, the call only fails when the program runs. Reading the shape of a type is harmless and passes.

```csharp
// Breaks the rule
public IReport Report(Type kind) =>
    (IReport)Activator.CreateInstance(kind);

// Follows it
public IReport Report(Func<IReport> report) =>
    report();
```

## What the rule reports

| Type | Methods |
| --- | --- |
| `Activator`, `Assembly` | `CreateInstance` |
| `MethodInfo`, `ConstructorInfo` | `Invoke` |
| `MethodInfo` | `CreateDelegate`, `MakeGenericMethod` |
| `PropertyInfo`, `FieldInfo` | `GetValue`, `SetValue` |
| `Type` | `InvokeMember` |
| `Delegate` | `DynamicInvoke`, `CreateDelegate` |

## What passes

- Everything that only reads a type passes: `GetMethods`, `GetProperties`, `GetCustomAttributes`, `IsAssignableFrom`.
- You can call a delegate by its own type: `report.Invoke()` on a `Func<IReport>`.
