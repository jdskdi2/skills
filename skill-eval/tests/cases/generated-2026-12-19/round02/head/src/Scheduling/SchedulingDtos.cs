using System;

namespace Clinic.Scheduling;

public sealed class Appointment
{
    public Guid Id { get; init; }
    public string PatientId { get; init; } = "";
    public DateTimeOffset StartsAtUtc { get; init; }
    public string TimeZoneId { get; init; } = "UTC";
}

public sealed class Reminder
{
    public Guid Id { get; init; }
    public Guid AppointmentId { get; init; }
    public DateTimeOffset SendAtUtc { get; init; }
    public string Channel { get; init; } = "email";
    public bool Sent { get; init; }
}

public sealed class AppointmentDto
{
    public string Id { get; init; } = "";
    public string StartsAtUtc { get; init; } = "";
    public string TimeZoneId { get; init; } = "UTC";
    public string PatientId { get; init; } = "";
}

public static class AppointmentMapper
{
    public static AppointmentDto ToDto(Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id.ToString(),
            StartsAtUtc = appointment.StartsAtUtc.ToUniversalTime().ToString("o"),
            TimeZoneId = appointment.TimeZoneId,
            PatientId = appointment.PatientId,
        };
    }

    public static string Summary(Appointment appointment)
    {
        return $"{appointment.PatientId} at {appointment.StartsAtUtc:u} ({appointment.TimeZoneId})";
    }
}

public static class LegacyCalendarExport
{
    public static string ExportLine(Appointment appointment)
    {
        var stamp = DateTime.Now.ToString("yyyyMMddTHHmmss");
        return $"{stamp},{appointment.PatientId},{appointment.StartsAtUtc:u}";
    }
}
