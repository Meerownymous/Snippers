using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Snippers.Tests.Types;

/// <summary>File with a static class that contains the given methods, along with posts to extend.</summary>
public sealed class PostSmartsFile(string methods) : IEnumerable<SyntaxTree>
{
    public IEnumerator<SyntaxTree> GetEnumerator() =>
        Enumerable.Repeat(
            CSharpSyntaxTree.ParseText(
                $$"""
                using System;
                using System.Collections.Generic;
                using System.Linq;
                using System.Threading.Tasks;

                interface IPosts { string Post(int id); IPosts With(IPosts others); }
                class GivenPosts(string post) : IPosts { public IPosts With(IPosts others) => others; public string Post(int id) => post; }
                class CachedPosts(IPosts posts) : IPosts { public IPosts With(IPosts others) => others; public string Post(int id) => posts.Post(id); }
                class AsPosts(Func<int, string> post) : IPosts { public IPosts With(IPosts others) => others; public string Post(int id) => post(id); }
                class AsWith(Func<int, string> post) : IPosts { public IPosts With(IPosts others) => others; public string Post(int id) => post(id); }
                class JoinedPosts(params IPosts[] posts) : IPosts { public IPosts With(IPosts others) => others; public string Post(int id) => posts[0].Post(id); }
                class PostFeed(IPosts[] posts) { public PostFeed(PostFeed feed, params IPosts[] more) : this(more) { } }
                class AreMany(IPosts posts, int limit, string name) { public bool Holds() => limit > 0; }

                class Page
                {
                    public const string TITLE = "Posts";
                    public static readonly string Nobody = "nobody";
                    public IPosts Posts;
                    public string Title { get; set; }
                    public string Author { get; set; }
                }

                class ReadPost(IPosts posts)
                {
                    public static implicit operator Task<string>(ReadPost post) => Task.FromResult(post.Text());
                    public static explicit operator string(ReadPost post) => post.Text();
                    private string Text() => posts.Post(1);
                }

                class PostOrNone(IPosts posts)
                {
                    public static implicit operator PostOrNone(GivenPosts posts) => new PostOrNone(posts);
                    public IPosts Posts() => posts;
                }

                static class CachedSmarts
                {
                    public static IPosts Cached(this IPosts posts) => new CachedPosts(posts);
                }

                static class PostMix
                {
                    public static IPosts Mixed(this IPosts posts, IPosts others) => new MixedPosts(posts, others);
                }

                class MixedPosts(IPosts posts, IPosts others) : IPosts { public IPosts With(IPosts more) => others; public string Post(int id) => posts.Post(id); }

                static class PostSmarts { {{methods}} }
                """,
                path: "Snippet.cs"
            ),
            1
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
