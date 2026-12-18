using Xunit;

namespace Shop.Checkout.Tests;

public sealed class DiscountServiceTests
{
    private sealed class FixedTax : ITaxRateProvider
    {
        public decimal GetRate(string region) => region == "CA" ? 0.0725m : 0m;
    }

    [Fact]
    public void NoDiscountKeepsSubtotal()
    {
        var svc = new DiscountService(new FixedTax());
        Assert.Equal(100m, svc.ApplyDiscount(100m, 0m));
    }

    [Fact]
    public void ZeroSubtotalStaysZero()
    {
        var svc = new DiscountService(new FixedTax());
        Assert.Equal(0m, svc.ApplyDiscount(0m, 0.10m));
    }

    [Fact]
    public void TaxRoundsToCent()
    {
        var svc = new DiscountService(new FixedTax());
        Assert.Equal(7.25m, svc.CalculateTax(100m, "CA"));
    }

    [Fact]
    public void TierLabelsAreNormalized()
    {
        var svc = new DiscountService(new FixedTax());
        Assert.Equal("Gold", svc.TierLabel(" GOLD "));
        Assert.Equal("Standard", svc.TierLabel(null));
    }

    [Fact]
    public void GiftCardOnlyCartIsDetected()
    {
        var svc = new DiscountService(new FixedTax());
        var lines = new[] { new CartLine("GC-1", 1, 25m, true) };
        Assert.True(svc.IsGiftCardOnly(lines));
    }
}
