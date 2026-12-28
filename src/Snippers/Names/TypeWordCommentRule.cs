using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Names;

// The rule is about the word type.
#pragma warning disable SNIP4003_TypeWordComment, SNIP4004_TypeWordName
/// <summary>A rule that reports a doc comment that speaks of a type, the media type of raw data let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeWordCommentRule() : RuleEnvelope(
    "SNIP4003_TypeWordComment",
    "A doc comment speaks of the thing itself",
    "The doc comment says '{0}'. Name the thing itself: \"The store of one entity\" in place of \"The store of entities of type T\".",
    DiagnosticSeverity.Error,
    new CommentInspection(
        (comment, _, _) =>
            Regex.Matches(
                new CommentProse(comment)
                    .Value(),
                TYPE_WORD,
                RegexOptions.IgnoreCase
            ).Cast<Match>()
                .Take(1)
                .Select(word => new object[] { word.Value })
    )
)
{
    private const string TYPE_WORD = @"(?<!\b(?:media|content|MIME)[ -])\btypes?\b";
}
#pragma warning restore SNIP4003_TypeWordComment, SNIP4004_TypeWordName
