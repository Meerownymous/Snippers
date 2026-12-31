using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class RecordFormTests
{
    [Fact]
    public void Rules_ReportAPartBesideItsOwnerOnce() =>
        Assert.Equal(
            ["SNIP1037_SurplusNesting"],
            new ReportedDiagnostics(
                [
                    new ForeignRecordRule(), new ScatteredPartRule(), new SurplusNestingRule()
                ],
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public interface IUseCase<TWish, TOutcome> { }
                        public sealed class Ordering : IUseCase<int, Ordering.Placed>
                        {
                            public sealed record Placed(Line[] Lines);
                            public sealed record Line(int Id);
                        }
                        """,
                        path: "Ordering.cs"
                    )
                ],
                """
                snippers.boundary_interfaces = IUseCase
                snippers.input_name = Wish
                """
            ).Select(diagnostic => diagnostic.Id)
        );

    [Fact]
    public void Rules_PassARecordOfAnotherProject() =>
        Assert.Empty(
            new ReportedDiagnostics(
                [
                    new ForeignRecordRule(), new ScatteredPartRule(), new SurplusNestingRule()
                ],
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public interface IUseCase<TWish, TOutcome> { }
                        public sealed class Ordering : IUseCase<Shop.Period, Ordering.Placed>
                        {
                            public sealed record Placed(Shop.Period Period);
                        }
                        public sealed class Paying : IUseCase<int, Shop.Period> { }
                        """,
                        path: "Ordering.cs"
                    )
                ],
                """
                snippers.boundary_interfaces = IUseCase
                snippers.input_name = Wish
                """,
                CSharpCompilation.Create(
                    "Shop",
                    [
                        CSharpSyntaxTree.ParseText("namespace Shop { public sealed record Period(int Days); }")
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );
}
