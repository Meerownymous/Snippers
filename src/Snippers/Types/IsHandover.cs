using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Snippers.Names;

namespace Snippers.Types;

/// <summary>Whether an extended object is passed a single new object whose class name contains the name of the method.</summary>
public sealed class IsHandover(IOperation expression, string methodName) : FactEnvelope(
    () =>
        expression is IInvocationOperation
        {
            TargetMethod: { MethodKind: MethodKind.Ordinary, ContainingType: { } owner },
            Instance: IParameterReferenceOperation extended,
            Arguments: { Length: 1 } handed
        } &&
        !new IsExtensionBlock(owner)
            .Holds() &&
        new IsExtendedParameter(extended.Parameter)
            .Holds() &&
        new Unconverted(handed[0].Value)
            .Value() is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation)
            .Holds() &&
        HoldsWords(made.Name, methodName)
)
{
    private static bool HoldsWords(string name, string words) =>
        $" {string.Join(" ", new NameWords(name))} "
            .Contains($" {string.Join(" ", new NameWords(words))} ");
}
