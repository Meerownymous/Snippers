using Microsoft.CodeAnalysis;

namespace Snippers;

/// <summary>Name of a member as its author wrote it, which for a getter is the name of its property.</summary>
public sealed class AuthoredName(ISymbol member) : ScalarEnvelope<string>(() =>
    member is IMethodSymbol { AssociatedSymbol: { } property } ? property.Name : member.Name
);
