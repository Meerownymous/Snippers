using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Whether the expression makes a new object of the extended class, from the extended object and a new part.</summary>
// The compiler wraps the values for a params parameter into a collection of its own, which counts for nothing here.
public sealed class IsExtendedCopy(IOperation expression) : FactEnvelope(
    () =>
        expression is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation)
            .Holds() &&
        Written(creation)
            .Take(1)
            .OfType<IParameterReferenceOperation>()
            .Any(first => IsExtendedOf(made, first.Parameter)) &&
        creation.Descendants()
            .Any(part => part is IObjectCreationOperation)
)
{
    private static IEnumerable<IOperation> Written(IObjectCreationOperation creation) =>
        creation.Descendants()
            .Where(part => !part.IsImplicit && part is not IArgumentOperation);

    private static bool IsExtendedOf(ITypeSymbol made, IParameterSymbol parameter) =>
        new IsExtendedParameter(parameter)
            .Holds() &&
        SymbolEqualityComparer.Default.Equals(made, parameter.Type);
}
