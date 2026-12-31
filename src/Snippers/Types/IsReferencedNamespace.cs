using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether a referenced assembly has the namespace.</summary>
public sealed class IsReferencedNamespace(string name, Compilation compilation) : FactEnvelope(() =>
    compilation.SourceModule
        .ReferencedAssemblySymbols
        .Any(assembly =>
            name.Split('.')
                .Aggregate(
                    new[] { assembly.GlobalNamespace },
                    (spaces, part) =>
                        spaces.SelectMany(space => space.GetNamespaceMembers())
                            .Where(space => space.Name == part)
                            .ToArray()
                ).Length > 0
        )
);
