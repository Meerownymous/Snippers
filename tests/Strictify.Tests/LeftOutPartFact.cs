using Microsoft.CodeAnalysis;

namespace Strictify.Tests;

/// <summary>Whether a rule asks for what an example leaves out: the interface of a class, its body or a doc comment.</summary>
public sealed class LeftOutPartFact(Diagnostic diagnostic) : FactEnvelope(() =>
    diagnostic.Id is "STRICT1003" or "STRICT1006" or "STRICT1008" or "STRICT1010" or "STRICT1014" or "STRICT1015"
);
