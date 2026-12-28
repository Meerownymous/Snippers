using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Whether the symbol is a method that xunit runs as a test.</summary>
public sealed class IsTest(ISymbol member) : FactEnvelope(() =>
    member.GetAttributes()
        .Select(attribute => attribute.AttributeClass)
        .OfType<INamedTypeSymbol>()
        .Any(attribute =>
            new Lineage(attribute)
                .Any(ancestor => ancestor.ToDisplayString() == "Xunit.FactAttribute")
        )
);
