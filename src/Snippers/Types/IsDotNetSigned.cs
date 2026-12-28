using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the assembly is signed with a key of the .NET runtime and its libraries.</summary>
public sealed class IsDotNetSigned(IAssemblySymbol assembly) : FactEnvelope(() =>
    string.Concat(
        assembly.Identity.PublicKeyToken
            .Select(part => part.ToString("x2"))
    ) is CORE_LIBRARY_TOKEN or RUNTIME_LIBRARIES_TOKEN or OPEN_LIBRARIES_TOKEN or FRAMEWORK_LIBRARIES_TOKEN
)
{
    private const string CORE_LIBRARY_TOKEN = "7cec85d7bea7798e";

    private const string RUNTIME_LIBRARIES_TOKEN = "b03f5f7f11d50a3a";

    private const string OPEN_LIBRARIES_TOKEN = "cc7b13ffcd2ddd51";

    private const string FRAMEWORK_LIBRARIES_TOKEN = "b77a5c561934e089";
}
