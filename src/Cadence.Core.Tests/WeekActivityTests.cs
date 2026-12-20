using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cadence.Core.Day;
using Event = Cadence.Core.Store.Event;
using Xunit;

namespace Cadence.Core.Tests;

public class WeekActivityTests
{
    // Fixed "now" so date math is deterministic: 2026-10-07 12:00 UTC.
    private static readonly DateTimeOffset Now = new(2026, 10, 7, 12, 0, 0, TimeSpan.Zero);

    private static Event Ev(string day) => new()
    {
        Id = "1",
        Day = day,
        Prev = "",
        Hash = "",
        At = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero).ToString("o"),
        Origin = Cadence.Core.EntryOrigin.Self,
        Kind = Cadence.Core.EntryKind.Activity,
        Type = "entry.created",
        PayloadJson = "{}",
    };

    [Fact]
    public void ReturnsExactlyNDays_OldestToNewest()
    {
        var result = WeekActivity.LastNDays(new List<Event>(), 7, Now);

        Assert.Equal(7, result.Count);
        // 7-day window ending 2026-10-07 → 2026-10-01 … 2026-10-07
        Assert.Equal("2026-10-01", result[0].Day);
        Assert.Equal("2026-10-07", result[6].Day);
    }

    [Fact]
    public void CountsEventsPerDay()
    {
        var events = new List<Event>
        {
            Ev("2026-10-07"),
            Ev("2026-10-07"),
            Ev("2026-10-05"),
        };

        var result = WeekActivity.LastNDays(events, 7, Now);

        // Index: Oct1=0 Oct2=1 Oct3=2 Oct4=3 Oct5=4 Oct6=5 Oct7=6
        Assert.Equal(1, result[4].Count); // Oct 5
        Assert.Equal(2, result[6].Count); // Oct 7
    }

    [Fact]
    public void DaysWithoutEventsAreZero()
    {
        var events = new List<Event> { Ev("2026-10-07") };

        var result = WeekActivity.LastNDays(events, 7, Now);

        Assert.Equal(0, result[0].Count); // Oct 1 has no events
        Assert.Equal(1, result[6].Count); // Oct 7
    }

    [Fact]
    public void EmptyEvents_AllZero()
    {
        var result = WeekActivity.LastNDays(new List<Event>(), 7, Now);

        Assert.All(result, d => Assert.Equal(0, d.Count));
    }

    [Fact]
    public void EventsOutsideWindowIgnored()
    {
        var events = new List<Event> { Ev("2026-09-01"), Ev("2026-10-07") };

        var result = WeekActivity.LastNDays(events, 7, Now);

        Assert.Equal(1, result[6].Count);                       // Oct 7 counts
        Assert.Equal(1, result.Sum(d => d.Count));              // total is exactly 1
    }

    [Fact]
    public void SingleDayWindow()
    {
        var events = new List<Event> { Ev("2026-10-07"), Ev("2026-10-06") };

        var result = WeekActivity.LastNDays(events, 1, Now);

        Assert.Single(result);
        Assert.Equal("2026-10-07", result[0].Day);
        Assert.Equal(1, result[0].Count); // only "today" counts
    }

    [Fact]
    public void NonPositiveDaysThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            WeekActivity.LastNDays(new List<Event>(), 0, Now));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            WeekActivity.LastNDays(new List<Event>(), -3, Now));
    }

    [Fact]
    public void NullEventsThrows()
    {
        Assert.Throws<ArgumentNullException>(() =>
            WeekActivity.LastNDays(null!, 7, Now));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-5, 0)]      // negative / no activity clamps to 0
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(5, 2)]
    [InlineData(6, 3)]
    [InlineData(9, 3)]
    [InlineData(10, 4)]
    [InlineData(250, 4)]     // very busy clamps to max
    public void HeatmapLevel_MapsCountToStableIntensity(int count, int expected)
    {
        Assert.Equal(expected, WeekActivity.HeatmapLevel(count));
    }

    [Fact]
    public void HeatmapLevel_IsMonotonicAndBounded()
    {
        // Level never decreases as count grows, and stays within 0–4.
        int prev = -1;
        for (int count = 0; count <= 50; count++)
        {
            int level = WeekActivity.HeatmapLevel(count);
            Assert.InRange(level, 0, 4);
            Assert.True(level >= prev, $"level decreased at count {count}");
            prev = level;
        }
    }
}