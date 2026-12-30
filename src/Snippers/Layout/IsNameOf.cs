using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Whether the call is a nameof.</summary>
public sealed class IsNameOf(InvocationExpressionSyntax call) : FactEnvelope(() =>
    call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }
);
