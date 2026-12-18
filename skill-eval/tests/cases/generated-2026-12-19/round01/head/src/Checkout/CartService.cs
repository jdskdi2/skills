using System;

namespace Shop.Checkout;

// Unchanged in this PR. Included because it calls DiscountService.
public sealed class CartService
{
    private readonly DiscountService _discounts;

    public CartService(DiscountService discounts)
    {
        _discounts = discounts;
    }

    public CheckoutTotals Checkout(decimal subtotal, string? tier, string region)
    {
        var rate = TierRate(tier);
        return _discounts.CalculateTotals(subtotal, rate, region);
    }

    // Tier rates are fractions of the subtotal: 0.10 means ten percent.
    private static decimal TierRate(string? tier)
    {
        return tier?.Trim().ToLowerInvariant() switch
        {
            "gold" => 0.10m,
            "silver" => 0.05m,
            "bronze" => 0.02m,
            _ => 0m,
        };
    }
}
