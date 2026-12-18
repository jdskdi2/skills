using System;

namespace Clinic.Scheduling;

// Unchanged in this PR. Included because it calls ReminderService.
public sealed class ReminderWorker
{
    private readonly ReminderService _reminders;

    public ReminderWorker(ReminderService reminders)
    {
        _reminders = reminders;
    }

    public void OnAppointmentBooked(Appointment appointment)
    {
        // The message bus delivers at least once, and this handler is
        // retried after transient failures, so it can run several times
        // for the same appointment.
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                _reminders.ScheduleReminder(appointment);
                return;
            }
            catch (TimeoutException) when (attempt < 3)
            {
                // Retry: the previous attempt may already have succeeded.
            }
        }
    }
}
