using System;

namespace Cadence.Core.Store;

/// <summary>
/// The day boundary and the refresh tick: when the day rolls over,
/// every surface reloads. Matches macOS Cadence Store.DayClock.
/// </summary>
public static class DayClock
{
    public static event EventHandler? DayChanged;

    /// <summary>
    /// Today's date in the local time zone.
    /// </summary>
    public static string Today => Cadence.Core.Time.LocalDate.TodayIn(TimeZoneInfo.Local);

    /// <summary>
    /// Check whether the day has rolled over since the last check.
    /// Call this periodically from the shell; raises DayChanged when it does.
    /// </summary>
    public static string? LastCheckedDate { get; private set; }

    public static void CheckDayRollover()
    {
        var today = Today;
        if (LastCheckedDate != null && LastCheckedDate != today)
        {
            DayChanged?.Invoke(null, EventArgs.Empty);
        }
        LastCheckedDate = today;
    }
}
