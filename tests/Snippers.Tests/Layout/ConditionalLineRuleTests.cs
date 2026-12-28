using Microsoft.CodeAnalysis;
using Snippers.Layout;
using Xunit;

namespace Snippers.Tests.Layout;

public sealed class ConditionalLineRuleTests
{
    [Fact]
    public void Rule_ReportsAQuestionMarkBehindTheCondition() =>
        Assert.Equal(
            ["SNIP2003_ConditionalLine"],
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft ? 0
                            : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAColonBehindTheFirstArm() =>
        Assert.Equal(
            ["SNIP2003_ConditionalLine"],
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                            ? 0 : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsSignsLevelWithTheConditionsLine() =>
        Assert.Equal(
            ["SNIP2003_ConditionalLine", "SNIP2003_ConditionalLine"],
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                        ? 0
                        : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsSignsOneLevelUnderABrokenChain() =>
        Assert.Equal(
            ["SNIP2003_ConditionalLine", "SNIP2003_ConditionalLine"],
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return likes
                            .Distinct()
                            .Count() > 0
                            ? 1
                            : 0;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesSignsOneLevelUnderTheCondition() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                            ? 0
                            : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesSignsTwoLevelsUnderABrokenChain() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return likes
                            .Distinct()
                            .Count() > 0
                                ? 1
                                : 0;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesSignsOneLevelUnderAClosingLineAroundABrokenChain() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return likes.Contains(
                            likes.Distinct()
                                .Count()
                        )
                            ? 1
                            : 0;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesSignsTwoLevelsUnderAClosingLineAroundABrokenChain() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return likes.Contains(
                            likes.Distinct()
                                .Count()
                        )
                                ? 1
                                : 0;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConditionalInsideTheArmOfAnother() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                            ? 0
                            : likes.Length > 1
                                ? 2
                                : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConditionalOnOneLine() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft ? 0 : 1;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConditionalAccessAndANullableSign() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int? Length(string? text) =>
                        text
                            ?.Length;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                            ? 0
                            : 1;
                    }
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_PassesTabs() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Sign(int[] likes, bool draft)
                    {
                        return draft
                            ? 0
                            : 1;
                    }
                }
                """.Replace("    ", "\t")
            )
        );

    [Fact]
    public void Rule_PassesARawStringInAnArm() =>
        Assert.Empty(
            new ReportedIds(
                new ConditionalLineRule(),
                """"
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Text(bool draft) =>
                        draft
                            ? """
                                draft
                                """
                            : "paid";
                }
                """"
            )
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new ConditionalLineRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
