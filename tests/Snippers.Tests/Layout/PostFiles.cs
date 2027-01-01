using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests.Layout;

/// <summary>Files with an interface for posts, with trimmed posts and what stands below them, and with smarts.</summary>
public sealed class PostFiles(string smarts, string belowTrimmedPosts = "") : IEnumerable<SyntaxTree>
{
    public IEnumerator<SyntaxTree> GetEnumerator()
    {
        yield return CSharpSyntaxTree.ParseText(
            "namespace Shop; public interface IPosts { string Post(int id); IPosts With(IPosts more); }",
            path: "IPosts.cs"
        );
        yield return CSharpSyntaxTree.ParseText(
            $"namespace Shop; public sealed class TrimmedPosts(IPosts inner) : IPosts {{ public string Post(int id) => inner.Post(id); public IPosts With(IPosts more) => more; }} {belowTrimmedPosts}",
            path: "TrimmedPosts.cs"
        );
        yield return CSharpSyntaxTree.ParseText(smarts, path: "PostSmarts.cs");
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
