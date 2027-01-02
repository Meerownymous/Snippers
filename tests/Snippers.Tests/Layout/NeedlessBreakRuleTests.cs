using Snippers.Layout;
using Xunit;

namespace Snippers.Tests.Layout;

public sealed class NeedlessBreakRuleTests
{
    [Theory]
    [InlineData(
        """
        public void Show() =>
            Print(new(
                Guid.NewGuid()
            ));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                payment
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order.Total
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                12
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Order()
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Retrying(
                payment
            ).Run();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print<
                Order
            >(order, 1);
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                order.IsOpen
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(
                new WrittenPosts([draft])
            ).Concat(new OpenedPosts(draft));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(order, 1)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Any(
                post => known.Contains(post)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .Close();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Cached(
                new Posts(folder)
            ).All();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new Invoice(order, 1)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(order
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new(order, 1)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new()
                .Text();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.With(
                new Invoice(order, 1)
            ).Concat(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(order)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Cached(new Posts(folder))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new(new Posts(folder))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(
                posts.Where(post => post.IsDraft)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(order).Length
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(texts.Of(order)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(new Invoice(order, 1))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Pair(new Invoice(order, 1), new Invoice(order, 2))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            ).Author(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Pair(post => post.IsDraft, draft => draft.IsOpen)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(posts.Select(post => tasks.Run(() => drafts.Of(post)))
            );
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                texts.Of(order)
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                !posts.Where(post => post.IsDraft)
                    .Any()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                posts.Where(post => post.IsDraft)
                    .Count() > 10
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                posts.Find(1)
                    .Invoice() is { } invoice
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            while (
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (order.IsOpen)
                Print(order);
            else if (
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            do
                Print(order);
            while (
                new Refusal(order, 1)
                    .Value()
            );
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                posts.Find(1)
                    ?.Invoice() is { }
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                var post in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                Order post in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                var (post, number) in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                (string post, int number) in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public async void Show()
        {
            await foreach (
                var post in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                var post in posts
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                var post in posts.Values
                    .Where(post => post.IsDraft)
            )
                Print(post);
        }
        """
    )]
    public void Rule_ReportsOneValueOnALineOfItsOwn(string member) =>
        Assert.Equal(
            ["SNIP2007_NeedlessBreak"],
            new ReportedIds(
                new NeedlessBreakRule(),
                $"public class Shop\n{{\n{member}\n}}"
            ).Where(id => id.StartsWith("SNIP"))
        );

    [Theory]
    [InlineData(
        """
        public void Show() =>
            Print(payment);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order,
                payment
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order.Lines()
                    .Count()
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order // the open one
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                left && right
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(order) { Total = 1 }
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Select(
                post => texts.Of(names.Of(post))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order(id)
                .Close();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .Close(id);
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order() // the open one
                .Close();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb, cccccccccccccccccccccccccc)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(
                    order,
                    payment
                )
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Invoice(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new Invoice(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .Branch()
                .Recall();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .Branch()!
                .Recall();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new Order()
                .Branch()
                .Length
                ;
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new(order) { Total = 1 }
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new Invoice(order, 1) // the open one
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(names.Of(order))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Cached(texts.Of(order))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new(texts.Of(order))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                posts.Where(post => post.IsDraft).Count()
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                orders.Invoice().Of(order)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(order) // the open one
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(
                    order,
                    payment
                )
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order,
                texts.Of(payment)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(order) + 1
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
            #if DEBUG
                texts.Of(order)
            #endif
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa)
            ).Author.Nameeeeeeeeeeeeeeeeeeeeeeeeeeeeeee;
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(texts.Of(
                new Invoice(order, 1)
            ), post => posts.Contains(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaabbbbbbbbbb));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                posts.Select(post => tasks.Run(() => drafts.Of(post)))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(
                removed.Select(id => (Id: id, Queue: (Action)(() => session.Delete<Order>(id))))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Select(
                post => tasks.Run(() => drafts.Of(post))
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(posts.Select(post => tasks.Run(() => drafts.Of(post))));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(removed.Select(id => (Id: id, Queue: (Action)(() => session.Delete<Order>(id)))));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Select(post => tasks.Run(() => drafts.Of(post)));
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (texts.Of(order))
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                order.IsOpen && order.IsPaid
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                order.IsOpen &&
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                posts.Where(post => post.IsDraft)
                    .Count()
                > 10
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                // the open one
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                new Refusal(aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, 1)
                    .Value()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                texts.Of(
                    order,
                    1
                )
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                texts.Of(
                    order,
                    1
                ).Of(order)
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (
                posts.Any(post =>
                    posts.Where(draft => draft.Author == post.Author)
                        .Count() > 1
                )
            )
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (Order post in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var (post, number) in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach ((string post, int number) in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public async void Show()
        {
            await foreach (var post in
                posts.Where(post => post.IsDraft)
                    .Distinct()
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in posts)
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                // the open ones
                var post in posts
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
        #if DEBUG
                var post in posts
        #endif
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (
                var ppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppppp in
                posts
            )
                Print(post);
        }
        """
    )]
    public void Rule_PassesABreakThatSeparatesSomething(string member) =>
        Assert.Empty(
            new ReportedIds(
                new NeedlessBreakRule(),
                $"public class Shop\n{{\n{member}\n}}"
            ).Where(id => id.StartsWith("SNIP"))
        );
}
