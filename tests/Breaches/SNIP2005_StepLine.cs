using System;

namespace Breaches.SNIP2005_StepLine;

public sealed class Discount(decimal total)
{
    public decimal Rate() => Math.Round(Math.Max(total, Math.Abs(total)));
}
