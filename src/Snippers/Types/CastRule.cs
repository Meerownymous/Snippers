using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>A rule that reports a cast and an as on an object, and passes the conversion of a value.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CastRule() : RuleEnvelope(
    "SNIP1021_Cast",
    "No object is cast",
    "Drop the cast to '{0}', for it leaves the type to the run. Let the value arrive as the type it needs, or name the type argument at the call.",
    DiagnosticSeverity.Error,
    new OperationInspection<IConversionOperation>(
        Report,
        OperationKind.Conversion
    )
)
{
    private static void Report(OperationAnalysisContext context, IConversionOperation conversion, DiagnosticDescriptor descriptor)
    {
        if (!conversion.IsImplicit && conversion.Type is { } symbol && (conversion.IsTryCast || IsOfAnObject(conversion)))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    conversion.Syntax.GetLocation(),
                    symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                )
            );
    }

    /// <summary>Whether the object stays as it is under another class, where a conversion would make a new value.</summary>
    private static bool IsOfAnObject(IConversionOperation conversion) =>
        // A null literal has no type of its own, and the cast gives it one.
        conversion.Operand.Type is { } &&
        conversion.GetConversion() is { IsReference: true } or { IsUnboxing: true };
}
