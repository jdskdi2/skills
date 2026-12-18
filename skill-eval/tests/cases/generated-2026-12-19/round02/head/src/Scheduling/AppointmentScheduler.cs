using System;
using System.Collections.Generic;
using System.Linq;

namespace Clinic.Scheduling;

public sealed class AppointmentScheduler
{
    private readonly IAppointmentStore _store;

    public AppointmentScheduler(IAppointmentStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Appointment Book(string patientId, DateTimeOffset startsAtUtc, string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(patientId))
            throw new ArgumentException("Patient is required.", nameof(patientId));
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(startsAtUtc, zone);
        if (local.Hour < 8 || local.Hour >= 18)
            throw new InvalidOperationException("Appointments run 08:00-18:00 local time.");

        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            StartsAtUtc = startsAtUtc.ToUniversalTime(),
            TimeZoneId = timeZoneId,
        };
        _store.Insert(appointment);
        return appointment;
    }

    public DateTimeOffset NextDaySameLocalTime(DateTimeOffset start, string timeZoneId)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(start, zone);
        var nextLocal = local.AddDays(1);
        return nextLocal.ToUniversalTime();
    }

    public IReadOnlyList<Appointment> Upcoming(IEnumerable<Appointment> appointments, DateTimeOffset nowUtc)
    {
        return appointments
            .Where(a => a.StartsAtUtc >= nowUtc)
            .OrderBy(a => a.StartsAtUtc)
            .ToList();
    }

    public bool Overlaps(Appointment a, Appointment b, TimeSpan duration)
    {
        var aEnd = a.StartsAtUtc + duration;
        var bEnd = b.StartsAtUtc + duration;
        return a.StartsAtUtc < bEnd && b.StartsAtUtc < aEnd;
    }

    public string DescribeLocal(Appointment appointment)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(appointment.TimeZoneId);
        var local = TimeZoneInfo.ConvertTime(appointment.StartsAtUtc, zone);
        return local.ToString("yyyy-MM-dd HH:mm");
    }

    public IReadOnlyList<string> WorkingHoursLabels()
    {
        var labels = new List<string>();
        for (var hour = 8; hour < 18; hour++)
            labels.Add($"{hour:00}:00");
        return labels;
    }
}

public interface IAppointmentStore
{
    void Insert(Appointment appointment);
}
