using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class ClassArgumentRuleTests
{
    [Theory]
    [InlineData("public interface IPost { int Size(); } public sealed class RamPost : IPost { public int Size() => 0; } public sealed class Posts { public System.Collections.Generic.List<RamPost> All() => new(); }")]
    [InlineData("public abstract class PostEnvelope { public int Size() => 0; } public sealed class Posts { public System.Collections.Generic.List<PostEnvelope> All() => new(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Posts { public System.Collections.Generic.List<System.Collections.Generic.List<RamPost>> All() => new(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Posts { public object All() => System.Array.Empty<RamPost>(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Likes : System.IEquatable<RamPost> { public bool Equals(RamPost other) => true; }")]
    public void Rule_ReportsAClassAsGenericArgument(string snippet) =>
        Assert.Equal(
            ["SNIP1019_ClassArgument"],
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public interface IPost { int Size(); } public sealed class Posts { public System.Collections.Generic.List<IPost> All() => new(); }")]
    [InlineData("public sealed record Post(string Text); public sealed class Posts { public System.Collections.Generic.List<Post> All() => new(); }")]
    [InlineData("public struct Post { } public sealed class Posts { public System.Collections.Generic.List<Post> All() => new(); }")]
    [InlineData("public enum Mood { Glad } public sealed class Posts { public System.Collections.Generic.List<Mood> All() => new(); }")]
    [InlineData("public sealed class Posts { public System.Collections.Generic.List<string> All() => new(); }")]
    [InlineData("public sealed class Posts<T> where T : class { public System.Collections.Generic.List<T> All() => new(); }")]
    public void Rule_PassesWhatIsNoClassOfTheCode(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Price : System.IEquatable<Price> { public bool Equals(Price other) => true; }")]
    [InlineData("public sealed class Price : System.IEquatable<Price> { bool System.IEquatable<Price>.Equals(Price other) => true; }")]
    [InlineData("public sealed class Price<T> : System.IComparable<Price<T>> { public int CompareTo(Price<T> other) => 0; }")]
    public void Rule_PassesAClassThatNamesItselfInItsContract(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class PaymentDeclinedException : System.Exception { } public sealed class Payments { public object All() => Xunit.Record.Exception(() => Xunit.Assert.Throws<PaymentDeclinedException>(() => { })); }")]
    [InlineData("public sealed class DraftAttribute : System.Attribute { } public sealed class Posts { public object Mark(System.Reflection.MemberInfo post) => System.Reflection.CustomAttributeExtensions.GetCustomAttribute<DraftAttribute>(post); }")]
    public void Rule_PassesAnExceptionAndAnAttribute(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed record NoTerms<TQuery>;", "NoTerms<RamPost>")]
    [InlineData("public interface IFixtureOf<T> { }", "IFixtureOf<RamPost>")]
    [InlineData("public interface ILog<T> { void Write(string line); }", "ILog<RamPost>")]
    [InlineData("public sealed record Pair<TName, T>(T Value);", "Pair<RamPost, string>")]
    [InlineData("public sealed record NoTerms<TQuery>;", "System.Collections.Generic.List<NoTerms<RamPost>>")]
    public void Rule_PassesAClassThatOnlyNames(string generic, string answer) =>
        Assert.Empty(
            new ReportedIds(
                new ClassArgumentRule(),
                $"public sealed class RamPost {{ }} {generic} public sealed class Posts {{ public {answer} All() => throw new System.Exception(); }}"
            )
        );

    [Theory]
    [InlineData("public sealed record Pair<TName, T>(T Value);", "Pair<string, RamPost>")]
    [InlineData("public interface IBox<T> { T Value(); }", "IBox<RamPost>")]
    [InlineData("public interface IBox<T> { void Put(T[] values); }", "IBox<RamPost>")]
    [InlineData("public interface IBox<T> { System.Collections.Generic.List<T> Values { get; } }", "IBox<RamPost>")]
    [InlineData("public interface IBox<T> { event System.Action<T> Filled; }", "IBox<RamPost>")]
    [InlineData("public sealed class Box<T> { private readonly T value; }", "Box<RamPost>")]
    [InlineData("public sealed class Box<T> where T : new() { }", "Box<RamPost>")]
    [InlineData("public sealed class Box<T> : System.Collections.Generic.List<T> { }", "Box<RamPost>")]
    [InlineData("public interface IBox<T> : System.Collections.Generic.IEnumerable<T> { }", "IBox<RamPost>")]
    public void Rule_ReportsAClassWhoseValueIsHeld(string generic, string answer) =>
        Assert.Contains(
            "SNIP1019_ClassArgument",
            new ReportedIds(
                new ClassArgumentRule(),
                $"public sealed class RamPost {{ }} {generic} public sealed class Posts {{ public {answer} All() => throw new System.Exception(); }}"
            )
        );

    [Fact]
    public void Rule_ReportsTheClassThatAMethodIsMadeFor() =>
        Assert.Equal(
            ["SNIP1019_ClassArgument"],
            new ReportedIds(
                new ClassArgumentRule(),
                "public sealed class RamPost { } public sealed class Posts { public void Register<T>() { } public void All() => Register<RamPost>(); }"
            )
        );

    [Fact]
    public void Rule_PassesAClassInADocComment() =>
        Assert.Empty(
            new ReportedIds(
                new ClassArgumentRule(),
                """
                public sealed class RamPost { }
                /// <summary>Like <see cref="System.Collections.Generic.List{RamPost}"/> and <see cref="Posts.With(System.Collections.Generic.List{RamPost})"/>.</summary>
                public sealed class Posts { public object With(object posts) => posts; }
                """
            )
        );

    [Theory]
    [InlineData("build_property.SnippersProjects = Shop", "SNIP1019_ClassArgument")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new ClassArgumentRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed class Orders { public System.Collections.Generic.List<CartOrder> All() => new(); }")
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText("public sealed class CartOrder { }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ClassArgumentRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
