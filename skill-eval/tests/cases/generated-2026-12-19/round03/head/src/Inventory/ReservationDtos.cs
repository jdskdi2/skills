using System;
using System.Text.Json.Serialization;

namespace Warehouse.Inventory;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReservationStatus
{
    Pending,
    Confirmed,
    Cancelled,
}

public sealed class Reservation
{
    public Guid Id { get; init; }
    public string ProductId { get; init; } = "";
    public string WarehouseId { get; init; } = "";
    public int QuantityUnits { get; init; }
    public ReservationStatus Status { get; init; }
}

public sealed class ReservationDto
{
    public string Id { get; init; } = "";
    public string ProductId { get; init; } = "";
    public string WarehouseId { get; init; } = "";
    public int QuantityUnits { get; init; }
    public ReservationStatus Status { get; init; }
}

public static class ReservationMapper
{
    public static ReservationDto ToDto(Reservation reservation)
    {
        return new ReservationDto
        {
            Id = reservation.Id.ToString(),
            ProductId = reservation.ProductId,
            WarehouseId = reservation.WarehouseId,
            QuantityUnits = reservation.QuantityUnits,
            Status = reservation.Status,
        };
    }

    public static string Summary(Reservation reservation)
    {
        return $"{reservation.ProductId} x{reservation.QuantityUnits} ({reservation.Status})";
    }
}

public static class LegacyWarehouseLabels
{
    public static string ShortLabel(string warehouseName)
    {
        return warehouseName.Substring(0, 3).ToUpperInvariant();
    }
}
