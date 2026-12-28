using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Snippers.Types;

/// <summary>A rule that reports a read of a OneOf through its IsT, AsT or TryPickT members.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OneOfMatchRule() : RuleEnvelope(
    "SNIP1017_OneOfMatch",
    "A OneOf is answered with Match",
    "'{0}' reads a OneOf by position and skips its other cases. Answer it with Match, one case for each outcome.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new OperationInspection<IPropertyReferenceOperation>(
            (read, operation, descriptor) => Report(read, operation.Property, descriptor),
            OperationKind.PropertyReference
        ),
        new OperationInspection<IInvocationOperation>(
            (call, operation, descriptor) => Report(call, operation.TargetMethod, descriptor),
            OperationKind.Invocation
        )
    )
)
{
    private static void Report(OperationAnalysisContext context, ISymbol member, DiagnosticDescriptor descriptor)
    {
        if (IsPositional(member.Name) &&
        new IsUnion(member.ContainingType)
            .Holds()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Operation.Syntax.GetLocation(),
                    member.Name
                )
            );
    }

    /// <summary>Whether the name is one of the three with the number of a case behind it.</summary>
    private static bool IsPositional(string name) =>
        new[] { "IsT", "AsT", "TryPickT" }
            .Any(access =>
                name.StartsWith(access, StringComparison.Ordinal)
                && name.Length > access.Length
                && name.Skip(access.Length)
                    .All(char.IsDigit)
            );
}
