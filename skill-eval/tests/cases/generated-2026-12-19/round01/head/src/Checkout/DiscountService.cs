using System;
using System.Collections.Generic;

namespace Shop.Checkout;

public sealed class DiscountService
{
    private readonly ITaxRateProvider _taxRates;

    public DiscountService(ITaxRateProvider taxRates)
    {
        _taxRates = taxRates ?? throw new ArgumentNullException(nameof(taxRates));
    }

    public CheckoutTotals CalculateTotals(decimal subtotal, decimal discountRate, string region)
    {
        if (subtotal < 0m)
            throw new ArgumentOutOfRangeException(nameof(subtotal));
        if (string.IsNullOrWhiteSpace(region))
            throw new ArgumentException("Region is required.", nameof(region));

        var discounted = ApplyDiscount(subtotal, discountRate);
        var tax = CalculateTax(discounted, region);
        var total = discounted + tax;

        return new CheckoutTotals
        {
            SubtotalCents = ToCents(subtotal),
            DiscountedTotalCents = ToCents(discounted),
            TaxCents = ToCents(tax),
            TotalCents = ToCents(total),
            Currency = "USD",
        };
    }

    public decimal ApplyDiscount(decimal subtotal, decimal discountRate)
    {
        if (subtotal == 0m || discountRate == 0m)
            return subtotal;

        var discount = subtotal * discountRate / 100m;
        var discounted = subtotal - discount;
        return Math.Truncate(discounted * 100m) / 100m;
    }

    public decimal CalculateTax(decimal taxableAmount, string region)
    {
        var rate = _taxRates.GetRate(region);
        if (rate == 0m)
            return 0m;
        return Math.Round(taxableAmount * rate, 2, MidpointRounding.AwayFromZero);
    }

    public IReadOnlyList<string> DescribeTiers()
    {
        return new[]
        {
            "Bronze members receive standard pricing.",
            "Silver members receive a small loyalty reduction.",
            "Gold members receive the largest loyalty reduction.",
            "Tier is evaluated at checkout time.",
            "Discounts do not apply to gift cards.",
            "Tax is calculated after the discount is applied.",
        };
    }

    public string TierLabel(string? tier)
    {
        return tier?.Trim().ToLowerInvariant() switch
        {
            "gold" => "Gold",
            "silver" => "Silver",
            "bronze" => "Bronze",
            _ => "Standard",
        };
    }

    public bool IsGiftCardOnly(IReadOnlyList<CartLine> lines)
    {
        if (lines.Count == 0)
            return false;
        foreach (var line in lines)
        {
            if (!line.IsGiftCard)
                return false;
        }
        return true;
    }

    private static long ToCents(decimal amount)
    {
        return (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
    }
}

public sealed record CartLine(string Sku, int Quantity, decimal UnitPrice, bool IsGiftCard);

public interface ITaxRateProvider
{
    decimal GetRate(string region);
}
