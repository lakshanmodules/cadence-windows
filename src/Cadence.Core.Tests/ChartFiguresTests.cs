using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cadence.Core.Charts;
using Event = Cadence.Core.Store.Event;
using Xunit;

namespace Cadence.Core.Tests;

public class ChartFiguresTests
{
    // Fixed "now" for deterministic date math: 2026-10-07 12:00 UTC.
    private static readonly DateTimeOffset Now = new(2026, 10, 7, 12, 0, 0, TimeSpan.Zero);

    private static Event Ev(string day, int hour = 9, EntryKind kind = EntryKind.Activity) => new()
    {
        Id = "1",
        Day = day,
        Prev = "",
        Hash = "",
        At = new DateTimeOffset(2026, 10, 1, hour, 0, 0, TimeSpan.Zero).ToString("o"),
        Origin = Cadence.Core.EntryOrigin.Self,
        Kind = kind,
        Type = "entry.created",
        PayloadJson = "{}",
    };

    // ---- CurrentStreak ----

    [Fact]
    public void Streak_EmptyEvents_IsZero()
    {
        Assert.Equal(0, ChartFigures.CurrentStreak(new List<Event>(), Now));
    }

    [Fact]
    public void Streak_ThreeConsecutiveDaysEndingToday()
    {
        var events = new List<Event>
        {
            Ev("2026-10-05"),
            Ev("2026-10-06"),
            Ev("2026-10-07"), // today
        };
        Assert.Equal(3, ChartFigures.CurrentStreak(events, Now));
    }

    [Fact]
    public void Streak_IncompleteTodayDoesNotBreakIt()
    {
        // Today (Oct 7) has no events yet; streak should count Oct 4–6.
        var events = new List<Event>
        {
            Ev("2026-10-04"),
            Ev("2026-10-05"),
            Ev("2026-10-06"),
        };
        Assert.Equal(3, ChartFigures.CurrentStreak(events, Now));
    }

    [Fact]
    public void Streak_StopsAtGap()
    {
        // Oct 7 and Oct 6 active, but Oct 5 missing → streak is 2.
        var events = new List<Event>
        {
            Ev("2026-10-03"),
            Ev("2026-10-06"),
            Ev("2026-10-07"),
        };
        Assert.Equal(2, ChartFigures.CurrentStreak(events, Now));
    }

    [Fact]
    public void Streak_MultipleEventsSameDayCountsOnce()
    {
        var events = new List<Event>
        {
            Ev("2026-10-07"),
            Ev("2026-10-07"),
            Ev("2026-10-07"),
        };
        Assert.Equal(1, ChartFigures.CurrentStreak(events, Now));
    }

    [Fact]
    public void Streak_NoRecentActivity_IsZero()
    {
        var events = new List<Event> { Ev("2026-09-01") };
        Assert.Equal(0, ChartFigures.CurrentStreak(events, Now));
    }

    [Fact]
    public void Streak_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.CurrentStreak(null!, Now));
    }

    // ---- ActivityByHour ----

    [Fact]
    public void ActivityByHour_AlwaysReturns24Hours()
    {
        var result = ChartFigures.ActivityByHour(new List<Event>());
        Assert.Equal(24, result.Count);
        Assert.Equal(Enumerable.Range(0, 24), result.Select(h => h.Hour));
    }

    [Fact]
    public void ActivityByHour_CountsPerHour()
    {
        var events = new List<Event>
        {
            Ev("2026-10-07", hour: 9),
            Ev("2026-10-07", hour: 9),
            Ev("2026-10-07", hour: 14),
        };
        var result = ChartFigures.ActivityByHour(events);

        Assert.Equal(2, result.First(h => h.Hour == 9).Count);
        Assert.Equal(1, result.First(h => h.Hour == 14).Count);
        Assert.Equal(0, result.First(h => h.Hour == 0).Count);
    }

    [Fact]
    public void ActivityByHour_SumsToEventCount()
    {
        var events = new List<Event>
        {
            Ev("2026-10-05", hour: 8),
            Ev("2026-10-06", hour: 12),
            Ev("2026-10-07", hour: 23),
        };
        var result = ChartFigures.ActivityByHour(events);
        Assert.Equal(events.Count, result.Sum(h => h.Count));
    }

    [Fact]
    public void ActivityByHour_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.ActivityByHour(null!));
    }

    // ---- KindCounts ----

    [Fact]
    public void KindCounts_GroupsByKind()
    {
        var events = new List<Event>
        {
            Ev("2026-10-07", kind: EntryKind.PullRequest),
            Ev("2026-10-07", kind: EntryKind.PullRequest),
            Ev("2026-10-07", kind: EntryKind.Review),
            Ev("2026-10-07", kind: EntryKind.Meeting),
        };
        var counts = ChartFigures.KindCounts(events);

        Assert.Equal(2, counts[EntryKind.PullRequest]);
        Assert.Equal(1, counts[EntryKind.Review]);
        Assert.Equal(1, counts[EntryKind.Meeting]);
        Assert.False(counts.ContainsKey(EntryKind.Initiative)); // absent kinds not present
    }

    [Fact]
    public void KindCounts_EmptyIsEmpty()
    {
        var counts = ChartFigures.KindCounts(new List<Event>());
        Assert.Empty(counts);
    }

    [Fact]
    public void KindCounts_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.KindCounts(null!));
    }

    // ---- SlipReasonCounts ----

    private static Event Slip(string reason) => new()
    {
        Id = "1",
        Day = "2026-10-07",
        Prev = "",
        Hash = "",
        At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
        Origin = Cadence.Core.EntryOrigin.Self,
        Kind = EntryKind.TaskSlipped,
        Type = "task.slip",
        PayloadJson = Ledger.EventPayload.Serialize(
            new Ledger.EventPayload.TaskSlipped { TaskId = "t1", Reason = reason }),
    };

    private static Event PlanAdd(bool selfInitiated) => new()
    {
        Id = "1",
        Day = "2026-10-07",
        Prev = "",
        Hash = "",
        At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
        Origin = Cadence.Core.EntryOrigin.Self,
        Kind = EntryKind.PlanTask,
        Type = "plan.add",
        PayloadJson = Ledger.EventPayload.Serialize(new Ledger.EventPayload.PlanTaskAdded
        {
            TaskId = "t1",
            Description = "task",
            IsSelfInitiated = selfInitiated,
        }),
    };

    [Fact]
    public void SlipReasonCounts_GroupsByReason_MostFrequentFirst()
    {
        var events = new List<Event>
        {
            Slip("blocked"),
            Slip("blocked"),
            Slip("overflow"),
            Slip("blocked"),
        };
        var result = ChartFigures.SlipReasonCounts(events);

        Assert.Equal(2, result.Count);
        Assert.Equal("blocked", result[0].Reason);
        Assert.Equal(3, result[0].Count);
        Assert.Equal("overflow", result[1].Reason);
        Assert.Equal(1, result[1].Count);
    }

    [Fact]
    public void SlipReasonCounts_IgnoresNonSlipEvents()
    {
        var events = new List<Event> { Ev("2026-10-07", kind: EntryKind.Activity) };
        Assert.Empty(ChartFigures.SlipReasonCounts(events));
    }

    [Fact]
    public void SlipReasonCounts_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.SlipReasonCounts(null!));
    }

    // ---- PlanTaskSplit ----

    [Fact]
    public void PlanTaskSplit_SplitsSelfInitiatedFromOther()
    {
        var events = new List<Event>
        {
            PlanAdd(true),
            PlanAdd(true),
            PlanAdd(false),
        };
        var (self, other) = ChartFigures.PlanTaskSplit(events);
        Assert.Equal(2, self);
        Assert.Equal(1, other);
    }

    [Fact]
    public void PlanTaskSplit_IgnoresNonPlanEvents()
    {
        var events = new List<Event> { Ev("2026-10-07", kind: EntryKind.Activity) };
        var (self, other) = ChartFigures.PlanTaskSplit(events);
        Assert.Equal(0, self);
        Assert.Equal(0, other);
    }

    [Fact]
    public void PlanTaskSplit_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.PlanTaskSplit(null!));
    }

    // ---- BeyondPlanByDay ----

    private static Event KindOn(string day, EntryKind kind) => new()
    {
        Id = "1",
        Day = day,
        Prev = "",
        Hash = "",
        At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
        Origin = Cadence.Core.EntryOrigin.Self,
        Kind = kind,
        Type = "entry.created",
        PayloadJson = "{}",
    };

    [Fact]
    public void BeyondPlanByDay_ReturnsRequestedWindowOldestToNewest()
    {
        var result = ChartFigures.BeyondPlanByDay(new List<Event>(), 5, Now);

        Assert.Equal(5, result.Count);
        // Oldest → newest, ending on `now`'s day (2026-10-07).
        Assert.Equal("2026-10-03", result[0].Day);
        Assert.Equal("2026-10-07", result[^1].Day);
    }

    [Fact]
    public void BeyondPlanByDay_CountsEachTrackedKindPerDay()
    {
        var events = new List<Event>
        {
            KindOn("2026-10-07", EntryKind.Meeting),
            KindOn("2026-10-07", EntryKind.Meeting),
            KindOn("2026-10-07", EntryKind.Incident),
            KindOn("2026-10-06", EntryKind.GenAI),
            // Not a beyond-the-plan kind — must be ignored.
            KindOn("2026-10-07", EntryKind.Activity),
            KindOn("2026-10-07", EntryKind.PullRequest),
        };

        var result = ChartFigures.BeyondPlanByDay(events, 3, Now);
        var today = result[^1];

        // Order matches BeyondKinds: Meeting, Initiative, Incident, GenAI.
        Assert.Equal(2, today.Counts[0]); // meetings
        Assert.Equal(0, today.Counts[1]); // initiatives
        Assert.Equal(1, today.Counts[2]); // incidents
        Assert.Equal(0, today.Counts[3]); // genai
        Assert.Equal(1, result[^2].Counts[3]); // genai on Oct 6
    }

    [Fact]
    public void BeyondPlanByDay_EveryDayHasFullKindVector()
    {
        var result = ChartFigures.BeyondPlanByDay(new List<Event>(), 4, Now);
        Assert.All(result, d => Assert.Equal(4, d.Counts.Count));
    }

    [Fact]
    public void BeyondPlanByDay_NullThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ChartFigures.BeyondPlanByDay(null!, 7, Now));
    }
}