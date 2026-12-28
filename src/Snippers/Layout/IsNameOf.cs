using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the call gives a name as text.</summary>
public sealed class IsNameOf(InvocationExpressionSyntax call) : FactEnvelope(() =>
    call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }
);
