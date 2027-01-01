using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Whether the member implements an interface from .NET or a package.</summary>
public sealed class IsPlatformMember(ISymbol member, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    new OriginalMembers(member)
        .Any(original =>
            original.ContainingType.TypeKind == TypeKind.Interface &&
            !new IsOfTheCode(original.ContainingAssembly, compilation, options)
                .Holds()
        )
);
