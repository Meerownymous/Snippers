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
            public interface IPriceList { string Name(); }
            public interface IInvoice { string Name(); }
            public interface IInvoiceLink { string Name(); }
            public interface ITitled { string All(); }
            public interface IPosts : ITitled { int Count(); }
            public sealed class PagedPosts : IPosts { public int Count() => 1; public string All() => ""; public int Newest(int count) => count; }
            public sealed class PostsFilter { }
            public sealed class Holder<T> { }
            namespace Shop.Posts { public sealed class Filter { } }
            """
        );
        yield return CSharpSyntaxTree.ParseText(snippet);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
