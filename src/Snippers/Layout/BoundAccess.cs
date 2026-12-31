using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Snippers.Layout;

/// <summary>Conditional access whose "?" comes before the member or element.</summary>
public sealed class BoundAccess(ExpressionSyntax binding) : ScalarEnvelope<ConditionalAccessExpressionSyntax>(() =>
    binding.Ancestors()
        .OfType<ConditionalAccessExpressionSyntax>()
        .First(access => access.WhenNotNull.Span.Contains(binding.Span))
);
