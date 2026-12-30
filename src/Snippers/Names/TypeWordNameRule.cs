using System;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

// This rule is about the word "type".
#pragma warning disable SNIP4003_TypeWordComment, SNIP4004_TypeWordName
/// <summary>Rule that reports a name that contains the word "type", except for the media type of raw data.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeWordNameRule() : RuleEnvelope(
    "SNIP4004_TypeWordName",
    "A name leaves the word type out",
    "'{0}' speaks of a type. Name the thing itself: what an 'IInvoice[] types' holds are 'invoices'.",
    DiagnosticSeverity.Error,
    new NameInspection(
        symbol => Regex.IsMatch(symbol.Name, TYPE_WORD)
            ? new[] { new object[] { symbol.Name } }
            : Array.Empty<object[]>()
    )
)
{
    private const string TYPE_WORD =
        "(?<![Mm]edia|[Cc]ontent|[Mm]ime|MIME|MEDIA_|CONTENT_|MIME_)(?:(?<![A-Za-z])types?|Types?|(?<![A-Z])TYPES?)(?![a-z]|Script)";
}
#pragma warning restore SNIP4003_TypeWordComment, SNIP4004_TypeWordName
