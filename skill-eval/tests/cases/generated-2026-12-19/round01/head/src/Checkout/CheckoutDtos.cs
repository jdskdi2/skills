using System;

namespace Shop.Checkout;

public sealed class CheckoutTotals
{
    public long SubtotalCents { get; init; }
    public long DiscountedTotalCents { get; init; }
    public long TaxCents { get; init; }
    public long TotalCents { get; init; }
    public string Currency { get; init; } = "USD";
}

public sealed class CheckoutRequest
{
    public string CartId { get; init; } = "";
    public string Region { get; init; } = "";
    public string? Tier { get; init; }
}

public static class CheckoutTotalsMapper
{
    public static CheckoutTotals FromAmounts(decimal subtotal, decimal discounted, decimal tax)
    {
        return new CheckoutTotals
        {
            SubtotalCents = (long)Math.Round(subtotal * 100m, MidpointRounding.AwayFromZero),
            DiscountedTotalCents = (long)Math.Round(discounted * 100m, MidpointRounding.AwayFromZero),
            TaxCents = (long)Math.Round(tax * 100m, MidpointRounding.AwayFromZero),
            TotalCents = (long)Math.Round((discounted + tax) * 100m, MidpointRounding.AwayFromZero),
            Currency = "USD",
        };
    }

    public static string Describe(CheckoutTotals totals)
    {
        return $"Subtotal {totals.SubtotalCents}c, tax {totals.TaxCents}c, total {totals.TotalCents}c";
    }
}

public static class LegacyReceiptFormatter
{
    public static string FormatDate(DateTime date)
    {
        return date.ToString("yyyy-dd-MM");
    }

    public static string FormatHeader(string storeName)
    {
        return storeName.Trim().ToUpperInvariant();
    }
}
