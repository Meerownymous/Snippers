using Xunit;

namespace Snippers.Tests.Layout;

public sealed class RuleAgreementTests
{
    [Theory]
    [InlineData(
        """
        public async Task<bool> Includes(Guid id) => await
            posts.Post(id)
                .Match(post => post.OwnerId == ownerId, _ => false);
        """
    )]
    [InlineData(
        """
        public async Task<Order[]> Overdue() => await
            orders
                .Matching(new IsOverdue(clock.Today()))
                .ToListAsync();
        """
    )]
    [InlineData(
        """
        public async Task<Order[]> Overdue() => await
            orders
                .Matching(
                    new IsOverdue(clock.Today())
                ).ToListAsync();
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public async Task Pause() => await new Pauses().Next();
        """
    )]
    [InlineData(
        """
        public async Task Pause() => await
            new Pauses()
                .Next();
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public string Label() =>
            new Label().Text()
                .Trim();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new VerifiedRamMemory()
                .NewBranch()
                .Recall();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            new VerifiedRamMemory().NewBranch()
                .Recall();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new Invoice(order, 1)
            );
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new(order, 1)
            );
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new(order, 1));
        """
    )]
    [InlineData(
        """
        public IPosts Composed() =>
            new CachedPosts(                  // answers again with what it read before
                new SpamCheckingPosts(        // throws at a post that reads as spam
                    new PostgresPosts(connection),
                    rules
                )
            );
        """
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) =>
            await new Retrying(
                payment,
                clock
            ).Run();
        """,
        "SNIP2004_ExpressionBodyLine"
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) => await
            new Retrying(
                payment,
                clock
            ).Run();
        """
    )]
    [InlineData(
        """
        public async Task Paid(IPayment payment) => await
            new Retrying(
                payment,
                clock
            )
                .Run();
        """,
        "SNIP2006_ClosingLine"
    )]
    [InlineData(
        """
        public int Drafts() =>
            posts.Where(post => {
                return post.IsDraft;
            })
        .Count();
        """,
        "SNIP2006_ClosingLine"
    )]
    [InlineData(
        """
        public int Drafts() =>
            posts.Where(post => {
                return post.IsDraft;
            })
            // the drafts alone
            .Count();
        """,
        "SNIP2002_ChainLine"
    )]
    [InlineData(
        """
        public decimal Total(Guid id) =>
            orders.Invoice(id)
                .Lines
                .Where(line =>
                    line.Tags.Any(tag =>
                        rules.Contains(
                            tag.Name()
                                .Trim()
                        )
                    )
                ).Sum(line => line.Total) > 0
                    ? orders.Invoice(id)
                        .Total
                    : 0m;
        """
    )]
    [InlineData(
        """"
        public void Show()
        {
            foreach (var line in
                orders.Invoice(id)
                    .Lines()
            )
                Console.WriteLine(
                    $"{line.Total().Rounded()}",
                    texts.Of(
                        """
                        Total
                        """
                    )
                );
        }
        """"
    )]
    [InlineData(
        """
        public string? Author(Guid id) =>
            posts
                .Find(
                    id.ToString()
                        .Trim()
                )?.Author()
                ?.Trim();
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(texts.Of(order));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                texts.Of(order)
            );
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show() =>
            Print(new Cached(new Posts(folder)));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                new Cached(new Posts(folder))
            );
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(drafts.Of(order))
                .Concat(posts.Where(post => post.IsDraft));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            posts.Concat(
                drafts.Of(order)
            ).Concat(posts.Where(post => post.IsDraft));
        """,
        "SNIP2007_NeedlessBreak"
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
                texts.Of(
                    names.Of(order)
                )
            );
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show() =>
            Print(texts.Of(names.Of(order)));
        """,
        "SNIP2005_StepLine"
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
            Print(new(new Posts(folder)));
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                order,
                texts.Of(order)
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print(order, texts.Of(order));
        """,
        "SNIP2005_StepLine", "SNIP2005_StepLine"
    )]
    [InlineData(
        """
        public void Show() =>
            Print(
                posts.Where(post => post.IsDraft)
                    .Count()
            );
        """
    )]
    [InlineData(
        """
        public void Show() =>
            Print((texts.Of(order) + 1).Trim(order));
        """,
        "SNIP2005_StepLine", "SNIP2005_StepLine"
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
        public void Show() =>
            Print(posts.Select(post => tasks.Run(() => drafts.Of(post)))
            );
        """,
        "SNIP2007_NeedlessBreak"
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
            if (
                new Refusal(order, 1)
                    .Value()
            )
                Print(order);
        }
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2002_ChainLine"
    )]
    [InlineData(
        """
        public void Show()
        {
            if (new Refusal(order, 1)
                    .Value())
                Print(order);
        }
        """,
        "SNIP2001_ClosingParenthesis"
    )]
    [InlineData(
        """
        public void Show()
        {
            if (new Refusal(order, 1).Value())
                Print(order);
        }
        """,
        "SNIP2005_StepLine"
    )]
    [InlineData(
        """
        public void Show()
        {
            if (!posts.Where(post => post.IsDraft)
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
            if (posts.Where(post => post.IsDraft)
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
            if (posts.Where(post => post.IsDraft)
                    .With(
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
            if (texts.Of(
                order,
                1
            ))
                Print(order);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            if (posts.Any(post =>
                posts.Where(draft => draft.Author == post.Author)
                    .Count() > 1
            ))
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
            if (new Refusal(order, 1)
                .Value() &&
                order.IsOpen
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
            else if (new Refusal(order, 1)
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
            while (new Refusal(order, 1)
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
                new Greeting()
                    .Text()
            )
                Print(order);
        }
        """,
        "SNIP2007_NeedlessBreak", "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show()
        {
            if (new Greeting().Text())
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
                var post in
                    posts.Where(post => post.IsDraft)
                        .Distinct()
            )
                Print(post);
        }
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2007_NeedlessBreak"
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
        """,
        "SNIP2007_NeedlessBreak"
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in posts.Values
                .Where(post => post.IsDraft)
            )
                Print(post);
        }
        """,
        "SNIP2005_StepLine"
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in texts.Of(
                order,
                1
            ))
                Print(post);
        }
        """,
        "SNIP2005_StepLine"
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in
                texts.Of(
                    order,
                    1
                )
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in
                order.IsOpen
                    ? posts
                    : drafts
            )
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in texts.Of(order))
                Print(post);
        }
        """
    )]
    [InlineData(
        """
        public void Show()
        {
            foreach (var post in
                new[] { order.Posts }
                    .OfType<Order>()
            )
                Print(post);
        }
        """
    )]
    public void Rules_AgreeOnWhatTheyReport(string member, params string[] ids) =>
        Assert.Equal(
            ids,
            new PackagedRules()
                .Where(rule => rule.SupportedDiagnostics[0].Id.StartsWith("SNIP200"))
                .SelectMany(rule => new ReportedIds(rule, $"public class Shop\n{{\n{member}\n}}"))
                .Where(id => id.StartsWith("SNIP"))
        );
}
