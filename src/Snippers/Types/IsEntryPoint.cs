using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the program starts in this method.</summary>
public sealed class IsEntryPoint(ISymbol member) : FactEnvelope(() =>
    member is IMethodSymbol { IsStatic: true, MethodKind: MethodKind.Ordinary } &&
    member.Name is WellKnownMemberNames.EntryPointMethodName or WellKnownMemberNames.TopLevelStatementsEntryPointMethodName
);
