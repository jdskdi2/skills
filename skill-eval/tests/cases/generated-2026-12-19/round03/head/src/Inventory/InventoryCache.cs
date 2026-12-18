using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Warehouse.Inventory;

public sealed class InventoryCache
{
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(30);
    private readonly ConcurrentDictionary<string, (int Value, DateTimeOffset ExpiresAt)> _entries = new();
    private readonly IStockStore _stock;

    public InventoryCache(IStockStore stock)
    {
        _stock = stock ?? throw new ArgumentNullException(nameof(stock));
    }

    public async Task<int> GetAvailableAsync(
        string productId, string warehouseId, CancellationToken ct = default)
    {
        var key = $"stock:{productId}";
        if (_entries.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTimeOffset.UtcNow)
            return entry.Value;

        var value = await _stock.GetAvailableAsync(productId, warehouseId, ct);
        _entries[key] = (value, DateTimeOffset.UtcNow + Ttl);
        return value;
    }

    public void Invalidate(string productId, string warehouseId)
    {
        _entries.TryRemove($"stock:{productId}:{warehouseId}", out _);
    }

    public int EntryCount => _entries.Count;

    public void Clear()
    {
        _entries.Clear();
    }
}
