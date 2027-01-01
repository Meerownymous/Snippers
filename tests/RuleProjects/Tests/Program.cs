using System;
using System.Linq;
using Bare;
using Snippers.Boilerplate.Testing;
using Strict;

Console.WriteLine(
    string.Join(
        ' ',
        new ReportedIds(new ClassRule(), "public class Order { }")
            .Concat(new ReportedIds(new InterfaceRule(), "public interface IOrder { }"))
    )
);
