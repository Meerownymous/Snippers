using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether a referenced assembly has the namespace.</summary>
public sealed class IsReferencedNamespace(string name, Compilation compilation) : FactEnvelope(() =>
    compilation.SourceModule
        .ReferencedAssemblySymbols
        .SelectMany(assembly => new NamedNamespaces(assembly.GlobalNamespace, name))
        .Any()
);
