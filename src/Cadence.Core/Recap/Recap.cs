using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Store;

namespace Cadence.Core.Recap;

/// <summary>
/// Recap frames: last full week, this month, the cycle, since last 1:1.
/// Matches macOS CadenceUI/Recap/Recap.swift.
/// </summary>
public sealed class Recap
{
    private readonly Cadence.Core.Store.Store _store;

    public Recap(Cadence.Core.Store.Store store)
    {
        _store = store;
    }

    public List<RecapFrame> GetFrames()
    {
        var now = DateTimeOffset.UtcNow;
        var frames = new List<RecapFrame>();

        // Last full week
        var lastWeekStart = now.AddDays(-(int)now.DayOfWeek).Date;
        var lastWeekEnd = lastWeekStart.AddDays(7);
        frames.Add(BuildFrame("last_week", "Last week", lastWeekStart, lastWeekEnd));

        // This month
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, now.Offset);
        frames.Add(BuildFrame("this_month", "This month", monthStart, now));

        // The cycle (90 days)
        var cycleStart = now.AddDays(-90);
        frames.Add(BuildFrame("cycle", "This cycle", cycleStart, now));

        // Since last 1:1 (placeholder - would be configurable)
        var lastOneOnOne = now.AddDays(-14); // Assume 2 weeks ago
        frames.Add(BuildFrame("since_last_1on1", "Since my last 1:1", lastOneOnOne, now));

        return frames;
    }

    private RecapFrame BuildFrame(string id, string title, DateTimeOffset start, DateTimeOffset end)
    {
        var events = _store.ReadLedger()
            .Where(e => DateTimeOffset.Parse(e.At) >= start && DateTimeOffset.Parse(e.At) < end)
            .ToList();

        var merged = events.Count(e => e.Kind == EntryKind.PullRequest && e.Subject?.Contains("merged") == true);
        var reviews = events.Count(e => e.Kind == EntryKind.Review);
        var activeDays = events.Select(e => DateTimeOffset.Parse(e.At).Date).Distinct().Count();

        return new RecapFrame
        {
            Id = id,
            Title = title,
            StartDate = start,
            EndDate = end,
            Summary = $"{merged} PRs merged, {reviews} reviews, {activeDays} active days",
            MergedCount = merged,
            ReviewCount = reviews,
            ActiveDays = activeDays,
        };
    }
}

public sealed class RecapFrame
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string Summary { get; set; } = string.Empty;
    public int MergedCount { get; set; }
    public int ReviewCount { get; set; }
    public int ActiveDays { get; set; }
}