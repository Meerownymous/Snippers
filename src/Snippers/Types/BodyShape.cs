using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Types;

/// <summary>Text of a method's body that stays the same if only its layout or the names of its variables change.</summary>
public sealed class BodyShape(IMethodSymbol method, MethodDeclarationSyntax declaration, Compilation compilation) : ScalarEnvelope<string>(() =>
{
    var symbolByName = new NamedSymbols(
        new BodyTokens(declaration),
        compilation.GetSemanticModel(declaration.SyntaxTree)
    ).ToImmutableDictionary();
    var labelByVariable = new VariableLabels(
        new BodyTokens(declaration)
            .Where(token => symbolByName.ContainsKey(token) && !IsArgumentName(token))
            .Select(name => symbolByName[name].OriginalDefinition)
    ).ToImmutableDictionary(SymbolEqualityComparer.Default);
    return $"{method.IsAsync} {FullName(method.ReturnType)} " + string.Join(
        " ",
        new BodyTokens(declaration)
            .Select(token =>
                symbolByName.TryGetValue(token, out var symbol)
                    ? NameShape(token, symbol, method, labelByVariable)
                    : TokenShape(token, method)
            )
    );
})
{
    private static string NameShape(
        SyntaxToken name, ISymbol symbol, IMethodSymbol method, ImmutableDictionary<ISymbol, string> labelByVariable
    ) =>
        symbol switch
        {
            IParameterSymbol parameter when IsArgumentName(name) => $"argument#{parameter.Ordinal}",
            IFieldSymbol { CorrespondingTupleField: { } element } =>
                IsPropertyName(name) ? $"{FullName(element)} {name.Text}" : FullName(element),
            _ when labelByVariable.TryGetValue(symbol.OriginalDefinition, out var label) =>
                IsPropertyName(name) ? $"{label} {name.Text}" : label,
            _ when SymbolEqualityComparer.Default.Equals(symbol.OriginalDefinition, method) => "this method",
            _ when IsOfSameClass(symbol, method) => OwnShape(symbol),
            _ => FullName(symbol)
        };

    private static bool IsOfSameClass(ISymbol symbol, IMethodSymbol method) =>
        SymbolEqualityComparer.Default.Equals(symbol.ContainingType?.OriginalDefinition, method.ContainingType);

    private static string OwnShape(ISymbol member) =>
        member is IFieldSymbol { HasConstantValue: true } constant
            ? $"{NameInClass(member)} = {SymbolDisplay.FormatPrimitive(constant.ConstantValue, quoteStrings: true, useHexadecimalNumbers: false)}"
            : NameInClass(member);

    private static string NameInClass(ISymbol member) =>
        new SymbolText(member, SymbolDisplayMemberOptions.None)
            .Value();

    private static string TokenShape(SyntaxToken token, IMethodSymbol method) =>
        token.Kind() switch
        {
            SyntaxKind.ThisKeyword when !IsBeforeDot(token) => FullName(method.ContainingType),
            SyntaxKind.BaseKeyword when !IsBeforeDot(token) && method.ContainingType.BaseType is { } parent => $"base {FullName(parent)}",
            _ => new TokenText(token)
                .Value()
        };

    private static bool IsBeforeDot(SyntaxToken token) => token.Parent?.Parent is MemberAccessExpressionSyntax;

    private static string FullName(ISymbol symbol) =>
        new SymbolText(symbol)
            .Value();

    private static bool IsArgumentName(SyntaxToken name) => name.Parent?.Parent is NameColonSyntax;

    private static bool IsPropertyName(SyntaxToken name) =>
        name.Parent?.FirstAncestorOrSelf<AnonymousObjectMemberDeclaratorSyntax>() is { NameEquals: null } member &&
        member.Expression.GetLastToken() == name;
}
