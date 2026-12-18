using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Warehouse.Inventory.Tests;

public sealed class ReservationServiceTests
{
    private sealed class FakeStock : IStockStore
    {
        public int Available = 100;
        public Task<int> GetAvailableAsync(string p, string w, CancellationToken ct) =>
            Task.FromResult(Available);
        public Task DecrementAsync(string p, string w, int q, CancellationToken ct)
        {
            Available -= q;
            return Task.CompletedTask;
        }
        public Task InsertReservationAsync(Reservation r, CancellationToken ct) =>
            Task.CompletedTask;
    }

    [Fact]
    public async Task ReserveDecrementsStock()
    {
        var stock = new FakeStock();
        var svc = new ReservationService(stock);
        var reservation = await svc.ReserveAsync("sku-1", "SEOUL-1", 5);
        Assert.Equal(95, stock.Available);
        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public async Task ReserveRejectsNonPositiveQuantity()
    {
        var svc = new ReservationService(new FakeStock());
        await Assert.ThrowsAsync<System.ArgumentOutOfRangeException>(
            () => svc.ReserveAsync("sku-1", "SEOUL-1", 0));
    }

    [Fact]
    public void WarehouseCodesAreListed()
    {
        var svc = new ReservationService(new FakeStock());
        Assert.Contains("SEOUL-1", svc.WarehouseCodes());
    }
}
