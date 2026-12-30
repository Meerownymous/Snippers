using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Snippers.Layout;

/// <summary>Whether the line of the token is exactly this many levels deeper than the line of the other token.</summary>
public sealed class IsDeeper(SyntaxToken token, SyntaxToken start, int levels, AnalyzerOptions options) : FactEnvelope(() =>
    BeginsInsideText(start) ||
    IndentationColumns(
        Indentation(token),
        LevelColumns(token, options)
    ) ==
    IndentationColumns(
        Indentation(start),
        LevelColumns(start, options)
    ) + levels * LevelColumns(start, options)
)
{
    private const int DEFAULT_LEVEL_COLUMNS = 4;

    private static bool BeginsInsideText(SyntaxToken token)
    {
        var begin = Line(token).Start + Indentation(token).Length;
        return token.SyntaxTree is { } file &&
            file.GetText()[begin] != '"' &&
            file.GetRoot()
                .FindToken(begin)
                .SpanStart < begin;
    }

    private static int IndentationColumns(string indentation, int levelColumns) =>
        indentation.Aggregate(
            0,
            (columns, sign) => columns + (sign == '\t' ? levelColumns - columns % levelColumns : 1)
        );

    private static string Indentation(SyntaxToken token) =>
        string.Concat(
            Line(token)
                .ToString()
                .TakeWhile(char.IsWhiteSpace)
        );

    private static TextLine Line(SyntaxToken token) =>
        token.SyntaxTree is { } file
            ? file.GetText()
                .Lines
                .GetLineFromPosition(token.SpanStart)
            : default;

    private static int LevelColumns(SyntaxToken token, AnalyzerOptions options) =>
        new[] { "indent_size", "tab_width" }
            .SelectMany(key => new ListedNames(options, token.GetLocation(), key))
            .Select(size => int.TryParse(size, out var columns) ? columns : 0)
            .Where(columns => columns > 0)
            .DefaultIfEmpty(DEFAULT_LEVEL_COLUMNS)
            .First();
}
