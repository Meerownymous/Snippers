using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Types;

/// <summary>Text of a token, without the indentation of a raw string.</summary>
public sealed class TokenText(SyntaxToken token) : ScalarEnvelope<string>(() =>
    token.Kind() is
        SyntaxKind.SingleLineRawStringLiteralToken or SyntaxKind.MultiLineRawStringLiteralToken or
        SyntaxKind.Utf8SingleLineRawStringLiteralToken or SyntaxKind.Utf8MultiLineRawStringLiteralToken
        ? $"{token.Kind()} {SymbolDisplay.FormatLiteral(token.ValueText, quote: true)}"
        : token.Text
);
