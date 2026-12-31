using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>
/// Rule that reports an interface without an envelope if several classes of its project implement it themselves.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MissingEnvelopeRule() : RuleEnvelope(
    "SNIP1038_MissingEnvelope",
    "An interface with several classes has an envelope",
    "{0} classes implement '{1}' by themselves, such as '{2}' and '{3}'. Write an abstract class '{4}' that takes a lambda for each member, and derive them from it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(started =>
    {
        var declared = new DeclaredSymbols(started.Compilation.Assembly.GlobalNamespace)
            .ToImmutableArray();
        started.RegisterSymbolAction(
            symbol => Report(symbol, declared, descriptor),
            SymbolKind.NamedType
        );
    })
)
{
    private static SymbolDisplayFormat NameWithPlace => new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces
    );

    private static void Report(
        SymbolAnalysisContext context,
        ImmutableArray<INamedTypeSymbol> declared,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Symbol is INamedTypeSymbol { TypeKind: TypeKind.Interface } contract && IsMadeForLambdas(contract))
        {
            var classes = declared.Where(symbol => MayDerive(symbol, contract, context.Options))
                .GroupBy(symbol => symbol.ToDisplayString(NameWithPlace))
                .Select(twins => twins.First().Name)
                .ToArray();
            if (classes.Length > 1 && !declared.Any(symbol => IsUsableEnvelope(symbol, contract)))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        new AuthoredLocation(contract, context.Options)
                            .Value(),
                        classes.Length,
                        contract.Name,
                        classes[0],
                        classes[1],
                        EnvelopeName(contract)
                    )
                );
        }
    }

    private static bool IsUsableEnvelope(INamedTypeSymbol symbol, INamedTypeSymbol contract) =>
        symbol.ContainingType is not { }
        && new IsEnvelopeOf(symbol, contract)
            .Holds();

    private static bool MayDerive(INamedTypeSymbol symbol, INamedTypeSymbol contract, AnalyzerOptions options) =>
        symbol is { TypeKind: TypeKind.Class, IsRecord: false, BaseType.SpecialType: SpecialType.System_Object }
        && new ImplementsByItself(symbol, contract)
            .Holds()
        && symbol.Locations
            .Any(location =>
                location.SourceTree is { } file
                && !new IsGenerated(file, options)
                    .Holds()
            );

    private static bool IsMadeForLambdas(INamedTypeSymbol contract) =>
        contract.Name.Length > 1
        && contract.Name[0] == 'I'
        && char.IsUpper(contract.Name[1])
        && contract.GetMembers()
            .Any(member => member.IsAbstract && !member.IsStatic && member is not INamedTypeSymbol)
        && contract.AllInterfaces
            .Add(contract)
            .SelectMany(known => known.GetMembers())
            .All(member =>
                !(member.IsStatic && member.IsAbstract)
                && !(member is IMethodSymbol method && NeedsItsOwnDelegate(method))
            );

    private static string EnvelopeName(INamedTypeSymbol contract) =>
        $"{contract.Name.Substring(1)}Envelope";

    private static bool NeedsItsOwnDelegate(IMethodSymbol method) =>
        method.IsGenericMethod
        || method.ReturnsByRef
        || method.ReturnsByRefReadonly
        || method.ReturnType.IsRefLikeType
        || method.Parameters
            .Any(parameter => parameter.RefKind != RefKind.None || parameter.Type.IsRefLikeType);
}
