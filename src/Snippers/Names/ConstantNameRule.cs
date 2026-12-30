using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>
/// Rule that reports a constant with a lowercase letter in its name, and any other member written in capitals.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConstantNameRule() : RuleEnvelope(
    "SNIP4002_ConstantName",
    "Constants alone are written in capitals",
    "'{0}' is {1}",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        member => Report(member, descriptor),
        SymbolKind.Field,
        SymbolKind.Property,
        SymbolKind.Method
    )
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var member = context.Symbol;
        if (IsNamedByAuthor(member) && Breaks(member))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(member, context.Options)
                        .Value(),
                    member.Name,
                    IsConstant(member)
                        ? "a const. Write it in capitals, such as MAX_BODY_BYTES."
                        : "no const. Write it with small letters, for capitals say that a value never changes."
                )
            );
    }

    private static bool IsNamedByAuthor(ISymbol member) =>
        member.ContainingType.TypeKind != TypeKind.Enum
        && !member.IsImplicitlyDeclared
        && member.CanBeReferencedByName
        && !new IsImposed(member)
            .Holds();

    private static bool Breaks(ISymbol member) =>
        IsConstant(member)
            ? member.Name.Any(char.IsLower)
            : IsInCapitals(member.Name);

    private static bool IsConstant(ISymbol member) =>
        member is IFieldSymbol { IsConst: true };

    private static bool IsInCapitals(string name) =>
        name.Count(char.IsUpper) > 1 && !name.Any(char.IsLower);
}
