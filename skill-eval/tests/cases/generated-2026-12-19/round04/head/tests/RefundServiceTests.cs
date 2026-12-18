using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Shop.Payments.Tests;

public sealed class RefundServiceTests
{
    private sealed class FakeRefunds : IRefundStore
    {
        public decimal Total;
        public Task<Refund?> FindByIdempotencyKeyAsync(string key, CancellationToken ct) =>
            Task.FromResult<Refund?>(null);
        public Task<decimal> TotalRefundedAsync(string orderId, CancellationToken ct) =>
            Task.FromResult(Total);
        public Task InsertAsync(Refund refund, CancellationToken ct)
        {
            Total += refund.Amount;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeOrders : IOrderStore
    {
        public Task<Order?> GetAsync(string orderId, CancellationToken ct) =>
            Task.FromResult<Order?>(new Order
            {
                Id = orderId,
                Total = 100m,
                PlacedAtUtc = DateTimeOffset.UtcNow.AddDays(-5),
            });
    }

    [Fact]
    public async Task PartialRefundIsAccepted()
    {
        var svc = new RefundService(new FakeRefunds(), new FakeOrders());
        var refund = await svc.IssueRefundAsync("o-1", 25m, "key-1");
        Assert.Equal(25m, refund.Amount);
    }

    [Fact]
    public async Task NonPositiveAmountIsRejected()
    {
        var svc = new RefundService(new FakeRefunds(), new FakeOrders());
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => svc.IssueRefundAsync("o-1", 0m, "key-2"));
    }

    [Fact]
    public void ReasonsAreListed()
    {
        var svc = new RefundService(new FakeRefunds(), new FakeOrders());
        Assert.Contains("damaged", svc.RefundReasons());
    }
}
