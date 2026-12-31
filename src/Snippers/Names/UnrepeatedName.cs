using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Names;

/// <summary>Name of an extension method, without the noun that its object already has.</summary>
// The noun stays if the method returns another kind of object or sets an option of a class, if an argument has the same
// noun, if a preposition precedes it, or if the object has a member with the short name.
public sealed class UnrepeatedName(IMethodSymbol method) : ScalarEnvelope<string>(() =>
    Shortened(
        method,
        new NameWords(method.Name)
            .ToArray(),
        Words(method.Parameters[0].Type)
    )
)
{
    private static string Shortened(IMethodSymbol method, IReadOnlyList<string> words, IReadOnlyList<string> nouns) =>
        IsRepeated(
            method,
            words,
            nouns,
            SharedCount(words, nouns)
        )
            ? FreeName(
                method,
                string.Concat(
                    words.Take(
                        words.Count - SharedCount(words, nouns)
                    )
                )
            )
            : method.Name;

    private static string FreeName(IMethodSymbol method, string shorter) =>
        new ObjectMembers(method.Parameters[0].Type)
            .Any(member => member.Name == shorter)
                ? method.Name
                : shorter;

    private static bool IsRepeated(IMethodSymbol method, IReadOnlyList<string> words, IReadOnlyList<string> nouns, int shared) =>
        shared > 0 &&
        words.Count > shared &&
        !SetsOption(method) &&
        !NeedsNoun(
            words[words.Count - shared - 1]
        ) &&
        Noun(method.ReturnType) == nouns[nouns.Count - 1] &&
        !method.Parameters
            .Skip(1)
            .SelectMany(parameter => new HandedObjects(parameter.Type))
            .Any(handed => Noun(handed) == nouns[nouns.Count - 1]);

    private static bool SetsOption(IMethodSymbol method) =>
        method.ReturnType.TypeKind != TypeKind.Interface &&
        SymbolEqualityComparer.Default.Equals(
            method.ReturnType.OriginalDefinition,
            method.Parameters[0].Type.OriginalDefinition
        );

    private static string Noun(ITypeSymbol symbol) =>
        Words(symbol)
            .DefaultIfEmpty(string.Empty)
            .Last();

    private static IReadOnlyList<string> Words(ITypeSymbol symbol) =>
        new NameWords(
            new BareName(symbol)
                .Value()
        ).ToArray();

    private static int SharedCount(IEnumerable<string> words, IEnumerable<string> nouns) =>
        words.Reverse()
            .Zip(
                nouns.Reverse(),
                (word, noun) => word == noun
            ).TakeWhile(same => same)
            .Count();

    private static bool NeedsNoun(string word) =>
        word is "As" or "With" or "Without" or "And" or "Or" or "Of" or "In" or "By" or "For" or "To" or "From" or "On" or "At" or "Than" or "Then"
            or "Except" or "Between" or "Before" or "After" or "Into" or "Until" or "Under" or "Over" or "Via" or "But";
}
