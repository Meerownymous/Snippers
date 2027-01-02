using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

    public Task Shown(IEnumerable<string> names) =>
        Task.WhenAll(names.Select(name => Task.Run(() => Console.WriteLine(name))));

    public Task Printed(IEnumerable<string> names) =>
        Task.WhenAll(
            names.Select(name => Task.Run(() => Console.WriteLine(name)))
        );

    public void Show(IEnumerable<string> names)
    {
        if (names.Where(name => name.Length > 3)
                .Any()
        )
            Console.WriteLine(total);
    }
}
