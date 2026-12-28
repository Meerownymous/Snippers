using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

/// <summary>A rule that reports a name of more than four words, the name of a test let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ShortNameRule() : RuleEnvelope(
    "SNIP4009_ShortName",
    "A name holds four words at most",
    "The {1} '{0}' holds {2} words. Keep four at most, and leave the rest to the folder and the signature.",
    DiagnosticSeverity.Warning,
    new NameInspection(
        Faults
    )
)
{
    private const int MAX_WORDS = 4;

    private static IEnumerable<object[]> Faults(ISymbol symbol)
    {
        var count = new NameWords(
            CountedName(symbol)
        ).Count();
        if (count > MAX_WORDS &&
        !new IsTest(symbol)
            .Holds()
        )
            yield return new object[] { symbol.Name, Kind(symbol), count };
    }

    /// <summary>The part of the name whose words count, the I of an interface and the Tests of a test class left out.</summary>
    private static string CountedName(ISymbol symbol) =>
        symbol switch
        {
            INamedTypeSymbol { TypeKind: TypeKind.Class } declared when declared.Name.EndsWith("Tests", StringComparison.Ordinal) =>
                declared.Name.Substring(0, declared.Name.Length - "Tests".Length),
            INamedTypeSymbol named => new BareName(named)
                .Value(),
            _ => symbol.Name
        };

    /// <summary>The kind of declaration, as a reader calls it.</summary>
    private static string Kind(ISymbol symbol) =>
        symbol switch
        {
            INamedTypeSymbol { IsRecord: true } => "record",
            INamedTypeSymbol declared => declared.TypeKind
                .ToString()
                .ToLowerInvariant(),
            IMethodSymbol { MethodKind: MethodKind.LocalFunction } => "local function",
            IMethodSymbol => "method",
            IPropertySymbol => "property",
            IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => "enum member",
            IFieldSymbol { IsConst: true } => "constant",
            IFieldSymbol => "field",
            IEventSymbol => "event",
            IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.AnonymousFunction } } =>
                "lambda parameter",
            IParameterSymbol => "parameter",
            ILocalSymbol { IsConst: true } => "constant",
            ILocalSymbol => "local",
            ITypeParameterSymbol => "type parameter",
            _ => "name"
        };
}
