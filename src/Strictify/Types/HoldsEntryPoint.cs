using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the program starts in the class.</summary>
public sealed class HoldsEntryPoint(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.GetMembers()
        .Any(member =>
            new IsEntryPoint(member)
                .Holds()
        )
);
