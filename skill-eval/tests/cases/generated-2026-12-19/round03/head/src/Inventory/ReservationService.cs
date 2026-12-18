using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Warehouse.Inventory;

public sealed class ReservationService
{
    private readonly IStockStore _stock;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public ReservationService(IStockStore stock)
    {
        _stock = stock ?? throw new ArgumentNullException(nameof(stock));
    }

    public async Task<Reservation> ReserveAsync(
        string productId, string warehouseId, int quantityUnits, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("Product is required.", nameof(productId));
        if (quantityUnits <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantityUnits));

        await _gate.WaitAsync(ct);
        try
        {
            var available = await _stock.GetAvailableAsync(productId, warehouseId, ct);
            if (available < quantityUnits)
                throw new InvalidOperationException("Insufficient stock.");

            await _stock.DecrementAsync(productId, warehouseId, quantityUnits, ct);
            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                WarehouseId = warehouseId,
                QuantityUnits = quantityUnits,
                Status = ReservationStatus.Confirmed,
            };
            await _stock.InsertReservationAsync(reservation, ct);
            return reservation;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<int> AvailableAsync(string productId, string warehouseId, CancellationToken ct = default)
    {
        return await _stock.GetAvailableAsync(productId, warehouseId, ct);
    }

    public IReadOnlyList<string> WarehouseCodes()
    {
        return new[] { "SEOUL-1", "BUSAN-1", "INCHEON-1" };
    }

    public string Describe(Reservation reservation)
    {
        return $"{reservation.QuantityUnits} x {reservation.ProductId} @ {reservation.WarehouseId}";
    }
}

public interface IStockStore
{
    Task<int> GetAvailableAsync(string productId, string warehouseId, CancellationToken ct);
    Task DecrementAsync(string productId, string warehouseId, int quantityUnits, CancellationToken ct);
    Task InsertReservationAsync(Reservation reservation, CancellationToken ct);
}
