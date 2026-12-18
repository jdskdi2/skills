using System;

namespace Shop.Payments;

public sealed class Order
{
    public string Id { get; init; } = "";
    public decimal Total { get; init; }
    public DateTimeOffset PlacedAtUtc { get; init; }
}

public sealed class Refund
{
    public Guid Id { get; init; }
    public string OrderId { get; init; } = "";
    public decimal Amount { get; init; }
    public string IdempotencyKey { get; init; } = "";
    public DateTimeOffset CreatedAtUtc { get; init; }
}

public sealed class RefundDto
{
    public string Id { get; init; } = "";
    public string OrderId { get; init; } = "";
    public decimal Amount { get; init; }
    public string CreatedAtUtc { get; init; } = "";
}

public sealed class RefundRequest
{
    public string OrderId { get; init; } = "";
    public decimal Amount { get; init; }
    public string Reason { get; init; } = "";
}

public static class RefundMapper
{
    public static RefundDto ToDto(Refund refund)
    {
        return new RefundDto
        {
            Id = refund.Id.ToString(),
            OrderId = refund.OrderId,
            Amount = refund.Amount,
            CreatedAtUtc = refund.CreatedAtUtc.ToUniversalTime().ToString("o"),
        };
    }

    public static string Summary(Refund refund)
    {
        return $"{refund.Amount:0.00} refunded for {refund.OrderId}";
    }
}

public static class LegacyRefundEmail
{
    public static string Subject(Order order, Refund refund)
    {
        return $"Your refund from {order.PlacedAtUtc:yyyy-MM-dd} is on its way";
    }
}
