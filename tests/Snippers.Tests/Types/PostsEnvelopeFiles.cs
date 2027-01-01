using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests.Types;

/// <summary>Files with a PostsEnvelope and the given snippet.</summary>
public sealed class PostsEnvelopeFiles(string snippet) : IEnumerable<SyntaxTree>
{
    public IEnumerator<SyntaxTree> GetEnumerator()
    {
        yield return CSharpSyntaxTree.ParseText(
            """
            global using System;
            global using System.Collections.Generic;
            global using System.Threading.Tasks;
            public abstract class PostsEnvelope(Func<int, Task<string>> post)
            {
                public PostsEnvelope(Func<int, string> post) : this(id => Task.FromResult(post(id))) { }
                public PostsEnvelope(Func<IEnumerable<int>> ids) : this(id => $"{ids()}") { }
                public PostsEnvelope(Action<int> remove) : this(id => "") { }
                public PostsEnvelope(Func<int, string> post, Action<int> remove) : this(post) { }
                public PostsEnvelope(PostsEnvelope inner, Func<int, string> post) : this(post) { }
                public Task<string> Post(int id) => post(id);
            }
            public abstract class PostsBase(Func<int, string> post) { public string Post(int id) => post(id); }
            """
        );
        yield return CSharpSyntaxTree.ParseText(snippet);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
