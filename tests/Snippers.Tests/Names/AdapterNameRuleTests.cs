using Microsoft.CodeAnalysis;
using Snippers.Names;
using Xunit;

namespace Snippers.Tests.Names;

public sealed class AdapterNameRuleTests
{
    [Theory]
    [InlineData("public class AsReport { }")]
    [InlineData("public interface IPosts { } public interface IReport { } public class AsReport : IPosts { }")]
    [InlineData("public interface IPosts { } public interface IReport { } public class AsPost : IPosts { }")]
    public void Rule_ReportsWhatBreaksIt(string snippet) =>
        Assert.Equal(
            ["SNIP4013_AdapterName"],
            new ReportedIds(new AdapterNameRule(), snippet)
        );

    [Theory]
    [InlineData("public interface IPosts { } public interface IReport { } public class AsPosts : IPosts { }")]
    [InlineData("public interface IPosts { } public interface IReport { } public abstract class PostsEnvelope : IPosts { } public class AsPosts : PostsEnvelope { }")]
    [InlineData("public interface IPosts { } public interface IReport { } public interface IPosts<T> { } public class AsPosts<T> : IPosts<T> { }")]
    [InlineData("public class Assembly { }")]
    [InlineData("public class As { }")]
    [InlineData("public record AsReport(int Id);")]
    [InlineData("public static class AsReport { }")]
    [InlineData("public struct AsReport { }")]
    public void Rule_PassesTheRest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new AdapterNameRule(), snippet)
        );

    [Fact]
    public void Rule_HasItsSeverityWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new AdapterNameRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
