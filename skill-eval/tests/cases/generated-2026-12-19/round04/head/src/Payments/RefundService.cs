using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Shop.Payments;

public sealed class RefundService
{
    private readonly IRefundStore _store;
    private readonly IOrderStore _orders;

    public RefundService(IRefundStore store, IOrderStore orders)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _orders = orders ?? throw new ArgumentNullException(nameof(orders));
    }

    public async Task<Refund> IssueRefundAsync(
        string orderId, decimal amount, string idempotencyKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            throw new ArgumentException("Order is required.", nameof(orderId));
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));

        var existing = await _store.FindByIdempotencyKeyAsync(idempotencyKey, ct);
        if (existing is not null)
            return existing;

        var order = await _orders.GetAsync(orderId, ct)
            ?? throw new InvalidOperationException("Order not found.");

        var ageDays = (DateTimeOffset.UtcNow - order.PlacedAtUtc).TotalDays;
        if (ageDays > 30)
            throw new InvalidOperationException("Refund window has closed.");

        var alreadyRefunded = await _store.TotalRefundedAsync(orderId, ct);
        var netAmount = amount - alreadyRefunded;
        if (netAmount <= 0m)
            throw new InvalidOperationException("Nothing left to refund.");
        if (alreadyRefunded + netAmount > order.Total)
            throw new InvalidOperationException("Refund exceeds order total.");

        var refund = new Refund
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Amount = Math.Round(netAmount, 2, MidpointRounding.AwayFromZero),
            IdempotencyKey = idempotencyKey,
            CreatedAtUtc = DateTimeOffset.UtcNow,
        };
        await _store.InsertAsync(refund, ct);
        return refund;
    }

    public IReadOnlyList<string> RefundReasons()
    {
        return new[] { "damaged", "wrong-item", "changed-mind", "late-delivery" };
    }

    public string Describe(Refund refund)
    {
        return $"Refund {refund.Amount:0.00} for order {refund.OrderId}";
    }
}

public interface IRefundStore
{
    Task<Refund?> FindByIdempotencyKeyAsync(string key, CancellationToken ct);
    Task<decimal> TotalRefundedAsync(string orderId, CancellationToken ct);
    Task InsertAsync(Refund refund, CancellationToken ct);
}

public interface IOrderStore
{
    Task<Order?> GetAsync(string orderId, CancellationToken ct);
}
