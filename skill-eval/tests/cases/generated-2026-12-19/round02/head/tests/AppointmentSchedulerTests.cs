using System;
using Xunit;

namespace Clinic.Scheduling.Tests;

public sealed class AppointmentSchedulerTests
{
    private sealed class MemoryStore : IAppointmentStore
    {
        public Appointment? Last;
        public void Insert(Appointment appointment) => Last = appointment;
    }

    [Fact]
    public void BookStoresUtcInstant()
    {
        var store = new MemoryStore();
        var scheduler = new AppointmentScheduler(store);
        var start = new DateTimeOffset(2026, 6, 1, 13, 0, 0, TimeSpan.Zero);
        var booked = scheduler.Book("p-1", start, "America/New_York");
        Assert.Equal(start, booked.StartsAtUtc);
    }

    [Fact]
    public void UpcomingIsSortedByInstant()
    {
        var scheduler = new AppointmentScheduler(new MemoryStore());
        var now = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);
        var later = new Appointment { StartsAtUtc = now.AddHours(5) };
        var sooner = new Appointment { StartsAtUtc = now.AddHours(1) };
        var result = scheduler.Upcoming(new[] { later, sooner }, now);
        Assert.Same(sooner, result[0]);
    }

    [Fact]
    public void OverlapDetectsSharedTime()
    {
        var scheduler = new AppointmentScheduler(new MemoryStore());
        var now = new DateTimeOffset(2026, 6, 1, 13, 0, 0, TimeSpan.Zero);
        var a = new Appointment { StartsAtUtc = now };
        var b = new Appointment { StartsAtUtc = now.AddMinutes(30) };
        Assert.True(scheduler.Overlaps(a, b, TimeSpan.FromHours(1)));
    }
}
