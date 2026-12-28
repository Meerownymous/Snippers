using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>A rule that reports an extension method that does more than make a new object of its namesake class, or hand one over.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InstantiatingSmartRule() : RuleEnvelope(
    "SNIP1025_InstantiatingSmart",
    "An extension method only instantiates",
    "'{0}' does more than make a new object of a class with its name. Put what it does into such a class, and let the method return a new one, or hand one to the object it extends.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationBlockAction(blocks => Report(blocks, descriptor))
)
{
    private static void Report(OperationBlockAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var name = AuthoredName(context.OwningSymbol);
        if (
            IsExtension(context.OwningSymbol) &&
            context.OperationBlocks
                .OfType<IBlockOperation>()
                .Any(body => !Instantiates(body, name))
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(context.OwningSymbol, context.Options)
                        .Value(),
                    name
                )
            );
    }

    private static bool IsExtension(ISymbol member) =>
        member is IMethodSymbol { IsExtensionMethod: true } ||
        // An operator has no name that a class could share.
        member is not IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator } &&
        member.ContainingType is { } owner &&
        new IsExtensionBlock(owner)
            .Holds();

    private static bool Instantiates(IBlockOperation body, string name) =>
        body.Operations.Length == 1 &&
        body.Operations[0] is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned } &&
        MakesOrHands(
            new Unconverted(returned)
                .Value(),
            name
        );

    private static bool MakesOrHands(IOperation returned, string name) =>
        IsNewNamesake(returned, name) ||
        new IsHandover(returned, name)
            .Holds();

    private static bool IsNewNamesake(IOperation returned, string name) =>
        returned is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation)
            .Holds() &&
        new IsNamesake(made.Name, name)
            .Holds();

    /// <summary>The name in the code, where the compiler calls the getter of a property get_Name.</summary>
    private static string AuthoredName(ISymbol member) =>
        member is IMethodSymbol { AssociatedSymbol: { } property } ? property.Name : member.Name;
}
