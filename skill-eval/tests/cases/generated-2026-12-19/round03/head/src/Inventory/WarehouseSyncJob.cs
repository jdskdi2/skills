using System.Threading;
using System.Threading.Tasks;

namespace Warehouse.Inventory;

// Unchanged in this PR. Included because it calls ReservationService.
public sealed class WarehouseSyncJob
{
    private readonly ReservationService _reservations;

    public WarehouseSyncJob(ReservationService reservations)
    {
        _reservations = reservations;
    }

    public async Task SyncSupplierShipmentAsync(
        string productId, string warehouseId, int casesReceived, CancellationToken ct = default)
    {
        // Supplier manifests count cases; each case holds 12 units.
        await _reservations.ReserveAsync(productId, warehouseId, casesReceived, ct);
    }
}
