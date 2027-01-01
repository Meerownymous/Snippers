using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>Rule that reports an extension method that does more than create a new object or pass one on.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InstantiatingSmartRule() : RuleEnvelope(
    "SNIP1025_InstantiatingSmart",
    "An extension method only instantiates",
    "'{0}' does more than make a new object of a class with its name. Put what it does into such a class, and let the method return a new one, or hand one to the object it extends or to a new object of the same class.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationBlockAction(blocks => Report(blocks, descriptor))
)
{
    private static void Report(OperationBlockAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var name = new AuthoredName(context.OwningSymbol)
            .Value();
        if (
            IsExtension(context.OwningSymbol) &&
            context.OperationBlocks
                .OfType<IBlockOperation>()
                .Any(body => !Instantiates(body, name) || Converts(body, context))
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

    private static bool Converts(IBlockOperation body, OperationBlockAnalysisContext context) =>
        body.Descendants()
            .Any(part =>
                new ConvertsItself(part, context.Compilation, context.Options)
                    .Holds()
            );

    private static bool MakesOrHands(IOperation returned, string name) =>
        IsNewNamesake(returned, name) ||
        new IsExtendedCopy(returned)
            .Holds() ||
        new IsHandover(returned, name)
            .Holds();

    private static bool IsNewNamesake(IOperation returned, string name) =>
        returned is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation)
            .Holds() &&
        new IsNamesake(made.Name, name)
            .Holds();
}
