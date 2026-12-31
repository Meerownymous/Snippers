using System.Collections;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Types;

namespace Snippers.Tests;

/// <summary>Every rule in the packages, found and loaded the same way as the compiler does.</summary>
public sealed class PackagedRules : IEnumerable<DiagnosticAnalyzer>
{
    public IEnumerator<DiagnosticAnalyzer> GetEnumerator() =>
        new AnalyzerFileReference(
            typeof(InterfaceCountRule).Assembly.Location,
            new GivenAssemblyLoader(typeof(InterfaceCountRule).Assembly)
        ).GetAnalyzers(LanguageNames.CSharp)
            .AsEnumerable()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Loader that returns the given assembly for every path.</summary>
    private sealed class GivenAssemblyLoader(Assembly assembly) : IAnalyzerAssemblyLoader
    {
        public Assembly LoadFromPath(string fullPath) => assembly;

        public void AddDependencyLocation(string fullPath) { }
    }
}
