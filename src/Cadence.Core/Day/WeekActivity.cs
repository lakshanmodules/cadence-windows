using System;
using System.Collections.Generic;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Day;

/// <summary>
/// Activity count for a single calendar day. <see cref="Day"/> is a "yyyy-MM-dd" key
/// matching <see cref="Event.Day"/>.
/// </summary>
public sealed record DayActivity(string Day, int Count);

/// <summary>
/// Computes per-day activity counts for the trailing window of days, so charts
/// (WeekBars, ConsistencyCalendar) can plot rhythm without re-deriving it each time.
/// Matches the data shape macOS Cadence Charts consume.
/// </summary>
public static class WeekActivity
{
    /// <summary>
    /// Counts ledger events per day for the last <paramref name="days"/> days, oldest → newest,
    /// ending on the calendar day that contains <paramref name="now"/>. Every day in the window
    /// appears exactly once; days with no events count as 0. Events whose <see cref="Event.Day"/>
    /// falls outside the window are ignored.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="days"/> is not positive.</exception>
    public static List<DayActivity> LastNDays(IReadOnlyList<Event> events, int days, DateTimeOffset now)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Day window must be positive.");

        ArgumentNullException.ThrowIfNull(events);

        var result = new List<DayActivity>(days);
        var endDay = now.Date;

        // Walk backwards from `days - 1` so the list is oldest → newest.
        for (var offset = days - 1; offset >= 0; offset--)
        {
            var dayKey = endDay.AddDays(-offset).ToString("yyyy-MM-dd");
            var count = 0;
            foreach (var e in events)
            {
                if (string.Equals(e.Day, dayKey, StringComparison.Ordinal))
                    count++;
            }
            result.Add(new DayActivity(dayKey, count));
        }

        return result;
    }

    /// <summary>
    /// Maps an activity count to a 0–4 intensity level for heatmap rendering
    /// (ConsistencyCalendar). 0 means no activity; higher means busier. Thresholds are
    /// fixed so the scale is stable and comparable day to day.
    /// </summary>
    public static int HeatmapLevel(int count)
    {
        return count switch
        {
            <= 0 => 0,
            <= 2 => 1,
            <= 5 => 2,
            <= 9 => 3,
            _ => 4,
        };
    }
}