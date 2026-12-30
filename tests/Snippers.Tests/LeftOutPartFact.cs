using Microsoft.CodeAnalysis;

namespace Snippers.Tests;

/// <summary>Whether a rule asks for something that an example leaves out, such as the interface of a class, its body or a doc comment.</summary>
public sealed class LeftOutPartFact(Diagnostic diagnostic) : FactEnvelope(() =>
    diagnostic.Id is "SNIP1003_InterfaceRequired" or "SNIP1006_MarkerInterface" or "SNIP1008_EmptyObject" or "SNIP1010_PublicMember" or "SNIP1014_PublicDocumentation" or "SNIP1015_MemberDocumentation"
);
