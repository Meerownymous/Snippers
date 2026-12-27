using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class InheritanceRuleTests
{
    [Theory]
    [InlineData("public abstract class Paper { } public sealed class Letter : Paper { }")]
    [InlineData("public class Paper { } public sealed class Letter : Paper { }")]
    [InlineData("public abstract class Paper<T> { } public sealed class Letter : Paper<int> { }")]
    [InlineData("public class PaperEnvelope { } public sealed class Letter : PaperEnvelope { }")]
    [InlineData("public static class Shop { public abstract class Paper { } private sealed class Letter : Paper { } }")]
    [InlineData("public abstract record Paper(string Address); public sealed record Letter(string Address) : Paper(Address);")]
    [InlineData("public abstract record PaperEnvelope(string Address); public sealed record Letter(string Address) : PaperEnvelope(Address);")]
    public void Rule_ReportsABaseClassOfTheCode(string snippet) =>
        Assert.Equal(
            ["STRICT1028"],
            new ReportedIds(new InheritanceRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachLevel() =>
        Assert.Equal(
            ["STRICT1028", "STRICT1028"],
            new ReportedIds(
                new InheritanceRule(),
                "public abstract class Paper { } public abstract class Mail : Paper { } public sealed class Letter : Mail { }"
            )
        );

    [Theory]
    [InlineData("public sealed class Letter { }")]
    [InlineData("public sealed record Letter(string Address);")]
    [InlineData("public interface IPaper { } public abstract class PaperEnvelope : IPaper { } public sealed class Letter : PaperEnvelope { }")]
    [InlineData("public interface IPaper { } public interface ILetter : IPaper { }")]
    [InlineData("public sealed class LostLetterException : System.Exception { }")]
    [InlineData("public abstract class Paper : System.IO.MemoryStream { }")]
    [InlineData("public struct Letter { }")]
    [InlineData("public enum Letter { Lost }")]
    [InlineData("public delegate void Letter();")]
    public void Rule_PassesATypeWithoutABaseClassOfTheCode(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InheritanceRule(), snippet)
        );

    [Fact]
    public void Rule_LeavesAnEnvelopeWithABaseClassToStrict4010() =>
        Assert.Empty(
            new ReportedIds(
                new InheritanceRule(),
                """
                public interface IPaper { }
                public abstract class PaperEnvelope : IPaper { }
                public abstract class LetterEnvelope : PaperEnvelope { }
                """
            )
        );
}
