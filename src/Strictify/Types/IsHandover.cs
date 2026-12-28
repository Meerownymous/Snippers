using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Strictify.Names;

namespace Strictify.Types;

/// <summary>Whether an extended object is handed one new object, of a class that holds the name of the method.</summary>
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
        IsExtended(extended.Parameter) &&
        new Unconverted(handed[0].Value)
            .Value() is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation)
            .Holds() &&
        HoldsWords(made.Name, methodName)
)
{
    private static bool IsExtended(IParameterSymbol parameter) =>
        parameter.Ordinal == 0 && OpensExtension(parameter.ContainingSymbol);

    private static bool OpensExtension(ISymbol holder) =>
        holder is IMethodSymbol { IsExtensionMethod: true } ||
        new IsExtensionBlock(holder)
            .Holds();

    /// <summary>Whether the words of one name stand together in another.</summary>
    private static bool HoldsWords(string name, string words) =>
        $" {string.Join(" ", new NameWords(name))} "
            .Contains($" {string.Join(" ", new NameWords(words))} ");
}
