using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports an extension method that does more than make a new object of its namesake class.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InstantiatingSmartRule() : RuleEnvelope(
    "STRICT1025",
    "An extension method only instantiates",
    "'{0}' does more than make a new object of a class with its name. Put what it does into such a class, and let the method return a new one.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationBlockAction(blocks => Report(blocks, descriptor))
)
{
    /// <summary>The kind of a block `extension(…)` of C# 14.</summary>
    private const TypeKind EXTENSION_BLOCK =
        // The compiler of these rules does not name that kind yet.
        (TypeKind)14;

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
                    context.OwningSymbol.AuthoredLocation(context.Options),
                    name
                )
            );
    }

    private static bool IsExtension(ISymbol member) =>
        member is IMethodSymbol { IsExtensionMethod: true } ||
        (member is { ContainingType.TypeKind: EXTENSION_BLOCK } and
            // An operator has no name that a class could share.
            not IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator });

    private static bool Instantiates(IBlockOperation body, string name) =>
        body.Operations.Length == 1 &&
        body.Operations[0] is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned } &&
        Unconverted(returned) is IObjectCreationOperation { Type: { } made } creation &&
        new IsInstantiation(creation).Holds() &&
        new IsNamesake(made.Name, name).Holds();

    /// <summary>The value ahead of its conversion to the type the method returns.</summary>
    private static IOperation Unconverted(IOperation value) =>
        value is IConversionOperation { IsImplicit: true } conversion ? Unconverted(conversion.Operand) : value;

    /// <summary>The name in the code, where the compiler calls the getter of a property get_Name.</summary>
    private static string AuthoredName(ISymbol member) =>
        member is IMethodSymbol { AssociatedSymbol: { } property } ? property.Name : member.Name;
}
