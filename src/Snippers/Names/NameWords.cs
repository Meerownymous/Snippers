using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Snippers.Names;

/// <summary>Words of a name, where several capitals in a row are one word and digits belong to the word before them.</summary>
public sealed class NameWords(string name) : IEnumerable<string>
{
    private const string WORD = @"\p{Lu}+(?!\p{Ll})\d*|\p{Lu}?\p{Ll}+\d*|\d+";

    public IEnumerator<string> GetEnumerator() =>
        Regex.Matches(name, WORD)
            .Cast<Match>()
            .Select(word => word.Value)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
