using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Generic;
using System.Linq;

namespace Snippers.Types;

/// <summary>
/// A rule that reports a question for the class of one object, the cases of a OneOf let pass.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClassQuestionRule() : RuleEnvelope(
    "SNIP1022_ClassQuestion",
    "No object is asked for its type",
    "Let the object answer for itself, through a method of its interface, in place of asking for its type. Where it is one of several outcomes, let each have its own case, as the Match of a OneOf does.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new OperationInspection<IIsTypeOperation>(
            (test, operation, descriptor) => ReportTest(test, operation.TypeOperand, descriptor),
            OperationKind.IsType
        ),
        new OperationInspection<IPatternOperation>(
            (pattern, operation, descriptor) => ReportTest(pattern, operation.NarrowedType, descriptor),
            OperationKind.TypePattern
        ),
        new OperationInspection<IDeclarationPatternOperation>(
            ReportDeclaration,
            OperationKind.DeclarationPattern
        ),
        new OperationInspection<IInvocationOperation>(
            ReportCall,
            OperationKind.Invocation
        ),
        new OperationInspection<IPatternOperation>(
            (pattern, operation, descriptor) => ReportRecursivePattern(pattern, operation.NarrowedType, descriptor),
            OperationKind.RecursivePattern
        )
    )
)
{
    private static void Report(OperationAnalysisContext context, DiagnosticDescriptor descriptor) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                descriptor,
                context.Operation.Syntax.GetLocation()
            )
        );

    private static void ReportTest(OperationAnalysisContext context, ITypeSymbol tested, DiagnosticDescriptor descriptor)
    {
        if (!AsksForACase(context.Operation, tested) && !AsksAForeignApi(context, tested))
            Report(context, descriptor);
    }

    private static void ReportDeclaration(
        OperationAnalysisContext context,
        IDeclarationPatternOperation pattern,
        DiagnosticDescriptor descriptor
    )
    {
        // A var pattern takes every value, null included, and asks for no type.
        if (!pattern.MatchesNull && !AsksForACase(pattern, pattern.NarrowedType) && !AsksAForeignApi(context, pattern.NarrowedType))
            Report(context, descriptor);
    }

    private static void ReportCall(OperationAnalysisContext context, IInvocationOperation call, DiagnosticDescriptor descriptor)
    {
        if (AsksForClass(call.TargetMethod) ||
        new IsLoneObjectFilter(call, context.Compilation, context.Options)
            .Holds()
        )
            Report(context, descriptor);
    }

    private static bool AsksForClass(IMethodSymbol method) =>
        method.Name == "GetType" &&
        // An exception hides the method of object with one of its own.
        method.ContainingType.ToDisplayString() is "object" or "System.Exception" or "System.Type";

    private static void ReportRecursivePattern(OperationAnalysisContext context, ITypeSymbol tested, DiagnosticDescriptor descriptor)
    {
        // Roslyn makes a pattern without syntax of its own for each step of { Post.Title: 0 }, and it names no type.
        if (context.Operation.Syntax is RecursivePatternSyntax { Type: { } })
            ReportTest(context, tested, descriptor);
    }

    /// <summary>Whether the value that is asked comes from a third-party API, which tells its objects apart by class alone.</summary>
    private static bool AsksAForeignApi(OperationAnalysisContext context, ITypeSymbol tested) =>
        AskedSymbols(context.Operation)
            .Any(declared =>
                new IsForeignQuestion(declared, tested, context.Compilation, context.Options)
                    .Holds()
            );

    /// <summary>What the asked value is declared as, or none where the compiler cannot tell.</summary>
    private static IEnumerable<ITypeSymbol> AskedSymbols(IOperation test) =>
        test switch
        {
            IIsTypeOperation { ValueOperand.Type: { } declared } => [declared],
            IPatternOperation pattern => [pattern.InputType],
            _ => []
        };

    /// <summary>Whether the test asks if the value of a OneOf holds the given case.</summary>
    private static bool AsksForACase(IOperation test, ITypeSymbol tested) =>
        test is IIsTypeOperation check
            ? ReadsTheCase(check.ValueOperand, tested)
            : new MatchedValues(test)
                .Any(value => ReadsTheCase(value, tested));

    /// <summary>Whether the operation reads the value of a OneOf that names the given case.</summary>
    private static bool ReadsTheCase(IOperation read, ITypeSymbol tested) =>
        read is IPropertyReferenceOperation { Property.Name: "Value" } value &&
        new IsUnion(value.Property.ContainingType)
            .Holds() &&
        // The type of a OneOf names every case, so no class comes next unseen. A class of a case may come next, as
        // anywhere.
        value.Property.ContainingType.TypeArguments
            .Contains(tested, SymbolEqualityComparer.Default);
}
