using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the call gives a name as text.</summary>
public sealed class IsNameOf(InvocationExpressionSyntax call) : FactEnvelope(() =>
    // The compiler settles the name.
    call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }
);
