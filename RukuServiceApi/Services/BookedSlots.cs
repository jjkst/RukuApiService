using Microsoft.EntityFrameworkCore;
using RukuServiceApi.Context;

namespace RukuServiceApi.Services;

/// <summary>
/// A time slot holds one booking per date and service. This finds the slots already taken,
/// so the timeslot list can hide them and a create or update can refuse them.
/// </summary>
public static class BookedSlots
{
    /// <param name="ignoreScheduleId">Leave out this booking (the one being updated).</param>
    /// <param name="ignoreUid">Leave out this user's bookings (they still see their own slot).</param>
    public static async Task<HashSet<string>> OnAsync(
        ApplicationDbContext context,
        DateTime date,
        IEnumerable<string> services,
        int? ignoreScheduleId = null,
        string? ignoreUid = null)
    {
        var day = date.Date;
        var nextDay = day.AddDays(1);
        var wanted = services.ToHashSet();

        // Services and Timeslots are JSON columns, so the date narrows in SQL and the rest in memory.
        var bookingsThatDay = await context.Schedules
            .AsNoTracking()
            .Where(s => s.SelectedDate >= day && s.SelectedDate < nextDay)
            .ToListAsync();

        return bookingsThatDay
            .Where(s => s.Id != ignoreScheduleId)
            .Where(s => ignoreUid == null || s.Uid != ignoreUid)
            .Where(s => s.Services.Any(wanted.Contains))
            .SelectMany(s => s.Timeslots)
            .ToHashSet();
    }
}
