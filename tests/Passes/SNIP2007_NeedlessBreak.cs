using System;

namespace Passes.SNIP2007_NeedlessBreak;

public sealed class Discount(decimal total, decimal shipping)
{
    public decimal Rate()
    {
        return Math.Round(Math.Max(total, shipping));
    }

    public decimal Rebate() =>
        Math.Round(
            Math.Max(
                total,
                Math.Abs(shipping)
            )
        );
}
