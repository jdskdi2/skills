using System;
using System.Collections.Generic;

namespace Clinic.Scheduling;

public sealed class ReminderService
{
    private readonly IReminderStore _store;

    public ReminderService(IReminderStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Reminder ScheduleReminder(Appointment appointment)
    {
        if (appointment is null)
            throw new ArgumentNullException(nameof(appointment));

        var reminder = new Reminder
        {
            Id = Guid.NewGuid(),
            AppointmentId = appointment.Id,
            SendAtUtc = appointment.StartsAtUtc.AddHours(-24),
            Channel = "email",
        };
        _store.Insert(reminder);
        return reminder;
    }

    public string ReminderText(Appointment appointment)
    {
        return $"Reminder: your appointment is at {appointment.StartsAtUtc:yyyy-MM-dd HH:mm} UTC.";
    }

    public IReadOnlyList<string> SupportedChannels()
    {
        return new[] { "email", "sms" };
    }

    public bool IsDue(Reminder reminder, DateTimeOffset nowUtc)
    {
        return reminder.SendAtUtc <= nowUtc && !reminder.Sent;
    }
}

public interface IReminderStore
{
    void Insert(Reminder reminder);
    Reminder? FindByAppointment(Guid appointmentId);
}
