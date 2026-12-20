using System;
using System.Collections.Generic;
using Event = Cadence.Core.Store.Event;

namespace Cadence.Core.Charts;

/// <summary>
/// Pure computations that feed the Insights charts. Kept free of WPF so every figure
/// can be unit-tested; the chart controls only render what these return.
/// </summary>
public static class ChartFigures
{
    /// <summary>One hour bucket: the hour (0–23) and how many events landed in it.</summary>
    public sealed record HourCount(int Hour, int Count);

    /// <summary>
    /// The current activity streak: consecutive days, ending today (or yesterday while
    /// today still has no activity), that each hold at least one ledger event. An
    /// unfinished today never breaks a streak.
    /// </summary>
    public static int CurrentStreak(IReadOnlyList<Event> events, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(events);

        var activeDays = new HashSet<string>();
        foreach (var e in events)
            activeDays.Add(e.Day);

        var day = now.Date;
        if (!activeDays.Contains(day.ToString("yyyy-MM-dd")))
        {
            // Today is still open — don't let it break the streak; look at yesterday.
            day = day.AddDays(-1);
            if (!activeDays.Contains(day.ToString("yyyy-MM-dd")))
                return 0;
        }

        var streak = 0;
        while (activeDays.Contains(day.ToString("yyyy-MM-dd")))
        {
            streak++;
            day = day.AddDays(-1);
        }
        return streak;
    }

    /// <summary>
    /// How much activity falls in each hour of the day (0–23), for the day-shape chart.
    /// Every hour is present; hours with nothing count zero.
    /// </summary>
    public static List<HourCount> ActivityByHour(IReadOnlyList<Event> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        var counts = new int[24];
        foreach (var e in events)
            counts[DateTimeOffset.Parse(e.At, null, System.Globalization.DateTimeStyles.RoundtripKind).Hour]++;

        var result = new List<HourCount>(24);
        for (var h = 0; h < 24; h++)
            result.Add(new HourCount(h, counts[h]));
        return result;
    }

    /// <summary>
    /// Events grouped by <see cref="EntryKind"/>, for the beyond-the-plan strata.
    /// </summary>
    public static Dictionary<EntryKind, int> KindCounts(IReadOnlyList<Event> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        var counts = new Dictionary<EntryKind, int>();
        foreach (var e in events)
            counts[e.Kind] = counts.GetValueOrDefault(e.Kind) + 1;
        return counts;
    }

    /// <summary>One slip reason and how many tasks slipped for it.</summary>
    public sealed record SlipCount(string Reason, int Count);

    /// <summary>
    /// Counts <c>task.slip</c> events grouped by their reason, most frequent first.
    /// The reason is read from the event payload; events without a parseable reason
    /// are grouped under "unspecified".
    /// </summary>
    public static List<SlipCount> SlipReasonCounts(IReadOnlyList<Event> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in events)
        {
            if (e.Kind != EntryKind.TaskSlipped)
                continue;

            var reason = "unspecified";
            var payload = Ledger.EventPayload.Deserialize<Ledger.EventPayload.TaskSlipped>(e.PayloadJson);
            if (!string.IsNullOrWhiteSpace(payload?.Reason))
                reason = payload.Reason;

            counts[reason] = counts.GetValueOrDefault(reason) + 1;
        }

        return counts
            .Select(kv => new SlipCount(kv.Key, kv.Value))
            .OrderByDescending(s => s.Count)
            .ThenBy(s => s.Reason, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// Splits self-initiated plan tasks from the rest, for the delivery diverging bar.
    /// </summary>
    public static (int SelfInitiated, int Other) PlanTaskSplit(IReadOnlyList<Event> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        var self = 0;
        var other = 0;
        foreach (var e in events)
        {
            if (e.Type != "plan.add")
                continue;

            var payload = Ledger.EventPayload.Deserialize<Ledger.EventPayload.PlanTaskAdded>(e.PayloadJson);
            if (payload?.IsSelfInitiated == true)
                self++;
            else
                other++;
        }
        return (self, other);
    }

    /// <summary>The entry kinds treated as "beyond the plan" for the strata chart.</summary>
    private static readonly EntryKind[] BeyondKinds =
    {
        EntryKind.Meeting, EntryKind.Initiative, EntryKind.Incident, EntryKind.GenAI,
    };

    /// <summary>One day's beyond-the-plan counts, one per tracked kind.</summary>
    public sealed record BeyondDay(string Day, IReadOnlyList<int> Counts);

    /// <summary>
    /// Counts beyond-the-plan work (meetings, initiatives, incidents, AI) for each of the
    /// last <paramref name="days"/> days, oldest → newest, so the strata chart can stack it.
    /// </summary>
    public static List<BeyondDay> BeyondPlanByDay(IReadOnlyList<Event> events, int days, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(events);

        var endDay = now.Date;
        var result = new List<BeyondDay>(days);
        for (var offset = days - 1; offset >= 0; offset--)
        {
            var dayKey = endDay.AddDays(-offset).ToString("yyyy-MM-dd");
            var counts = new int[BeyondKinds.Length];
            foreach (var e in events)
            {
                if (!string.Equals(e.Day, dayKey, StringComparison.Ordinal))
                    continue;
                for (var k = 0; k < BeyondKinds.Length; k++)
                {
                    if (e.Kind == BeyondKinds[k]) { counts[k]++; break; }
                }
            }
            result.Add(new BeyondDay(dayKey, counts));
        }
        return result;
    }
}