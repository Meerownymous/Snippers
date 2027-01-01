using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Boilerplate.Testing;

/// <summary>Assemblies that this process runs on.</summary>
public sealed class PlatformReferences : IEnumerable<MetadataReference>
{
    public IEnumerator<MetadataReference> GetEnumerator() =>
        $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
