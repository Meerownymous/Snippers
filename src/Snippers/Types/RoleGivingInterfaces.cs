using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Those of the given interfaces that give a class its role, the plumbing of .NET such as IDisposable left out.</summary>
public sealed class RoleGivingInterfaces(IEnumerable<INamedTypeSymbol> interfaces) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        interfaces.Where(contract => !IsLanguagePlumbing(contract))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private bool IsLanguagePlumbing(INamedTypeSymbol contract) =>
        new IsDisposal(contract)
            .Holds() ||
        FullName(contract) switch
        {
            "System.IEquatable`1" => true,
            "System.IComparable`1" => true,
            "System.Collections.IEnumerable" => interfaces.Any(BringsGenericEnumerable),
            _ => false
        };

    private static bool BringsGenericEnumerable(INamedTypeSymbol contract) =>
        contract.AllInterfaces.Prepend(contract)
            .Any(brought => FullName(brought) == "System.Collections.Generic.IEnumerable`1");

    private static string FullName(INamedTypeSymbol contract) =>
        $"{contract.ContainingNamespace.ToDisplayString()}.{contract.MetadataName}";
}
