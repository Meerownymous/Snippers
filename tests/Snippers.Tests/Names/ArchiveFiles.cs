using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests.Names;

/// <summary>Files with some interfaces and the given snippet.</summary>
public sealed class ArchiveFiles(string snippet) : IEnumerable<SyntaxTree>
{
    public IEnumerator<SyntaxTree> GetEnumerator()
    {
        yield return CSharpSyntaxTree.ParseText(
            """
            public interface IArchive<T> { T Details(); }
            public interface IUseCase { string Name(); }
            public interface ISeed { string Name(); }
            public interface ISeedLink { string Name(); }
            public interface IPosts { int Count(); }
            public sealed class PagedPosts : IPosts { public int Count() => 1; }
            """
        );
        yield return CSharpSyntaxTree.ParseText(snippet);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
