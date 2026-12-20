using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Model;
using Cadence.Core.Store;

namespace Cadence.Core.Insights;

/// <summary>
/// Nine insights chapters with numbers, claims, and pictures.
/// Matches macOS CadenceUI/Insights/InsightsModel.swift.
/// </summary>
public sealed class InsightsModel
{
    private readonly Cadence.Core.Store.Store _store;
    private readonly string _range;

    public InsightsModel(Cadence.Core.Store.Store store, string range = "week")
    {
        _store = store;
        _range = range;
    }

    public List<InsightsChapter> GetChapters()
    {
        var (start, end) = GetRangeDates();
        var events = _store.ReadLedger()
            .Where(e => DateTimeOffset.Parse(e.At) >= start && DateTimeOffset.Parse(e.At) < end)
            .ToList();

        return new List<InsightsChapter>
        {
            BuildPlanChapter(events),
            BuildStreakChapter(events),
            BuildConsistencyChapter(events),
            BuildDeliveryChapter(events),
            BuildReviewsChapter(events),
            BuildBeyondPlanChapter(events),
            BuildSlippedChapter(events),
            BuildDayShapeChapter(events),
            BuildAiChapter(events),
        };
    }

    private (DateTimeOffset start, DateTimeOffset end) GetRangeDates()
    {
        var now = DateTimeOffset.UtcNow;
        return _range switch
        {
            "week" => (now.AddDays(-7), now),
            "month" => (now.AddDays(-30), now),
            "cycle" => (now.AddDays(-90), now),
            _ => (now.AddDays(-7), now),
        };
    }

    private InsightsChapter BuildPlanChapter(List<Event> events)
    {
        var planned = events.Count(e => e.Type == "plan.add");
        var committed = events.Count(e => e.Type == "plan.commit");

        return new InsightsChapter
        {
            Id = "plan",
            Title = "Plan",
            Number = planned.ToString(),
            Unit = "tasks",
            Claim = committed > 0 ? "You committed a plan this week" : "No plan committed",
            Comparison = $"Planned: {planned}, Committed: {committed}",
            Picture = planned.ToString(),
            PictureSubtitle = "tasks planned",
        };
    }

    private InsightsChapter BuildStreakChapter(List<Event> events)
    {
        var streak = CalculateStreak(events);
        return new InsightsChapter
        {
            Id = "streak",
            Title = "Streak",
            Number = streak.ToString(),
            Unit = streak == 1 ? "day" : "days",
            Claim = streak > 0 ? $"You're on a {streak}-day streak" : "No active streak",
            Comparison = "Consecutive days with activity",
            Picture = streak.ToString(),
            PictureSubtitle = "day streak",
        };
    }

    private InsightsChapter BuildConsistencyChapter(List<Event> events)
    {
        var activeDays = events.Select(e => DateTimeOffset.Parse(e.At).Date).Distinct().Count();
        return new InsightsChapter
        {
            Id = "consistency",
            Title = "Consistency",
            Number = activeDays.ToString(),
            Unit = activeDays == 1 ? "day" : "days",
            Claim = activeDays > 0 ? $"Active {activeDays} days this period" : "No activity",
            Comparison = "Days with at least one entry",
            Picture = activeDays.ToString(),
            PictureSubtitle = "active days",
        };
    }

    private InsightsChapter BuildDeliveryChapter(List<Event> events)
    {
        var merged = events.Count(e => e.Kind == EntryKind.PullRequest && e.Subject?.Contains("merged") == true);
        return new InsightsChapter
        {
            Id = "delivery",
            Title = "Delivery",
            Number = merged.ToString(),
            Unit = "PRs",
            Claim = merged > 0 ? $"You merged {merged} pull requests" : "No PRs merged",
            Comparison = "Merged pull requests",
            Picture = merged.ToString(),
            PictureSubtitle = "PRs merged",
        };
    }

    private InsightsChapter BuildReviewsChapter(List<Event> events)
    {
        var reviews = events.Count(e => e.Kind == EntryKind.Review);
        return new InsightsChapter
        {
            Id = "reviews",
            Title = "Reviews",
            Number = reviews.ToString(),
            Unit = reviews == 1 ? "review" : "reviews",
            Claim = reviews > 0 ? $"You gave {reviews} reviews" : "No reviews",
            Comparison = "Code and document reviews",
            Picture = reviews.ToString(),
            PictureSubtitle = "reviews",
        };
    }

    private InsightsChapter BuildBeyondPlanChapter(List<Event> events)
    {
        // Beyond the plan: meetings, mentoring, incidents (simplified check for now)
        var beyond = events.Count(e => e.Kind == EntryKind.Activity && e.Subject?.Contains("meeting") == true);
        return new InsightsChapter
        {
            Id = "beyond_plan",
            Title = "Beyond the plan",
            Number = beyond.ToString(),
            Unit = "items",
            Claim = beyond > 0 ? $"You logged {beyond} beyond-the-plan items" : "No beyond-the-plan work",
            Comparison = "Meetings, mentoring, incidents",
            Picture = beyond.ToString(),
            PictureSubtitle = "beyond plan",
        };
    }

    private InsightsChapter BuildSlippedChapter(List<Event> events)
    {
        var slipped = events.Count(e => e.Type == "task.resolve" && e.Subject?.Contains("slipped") == true);
        return new InsightsChapter
        {
            Id = "slipped",
            Title = "Slipped",
            Number = slipped.ToString(),
            Unit = "tasks",
            Claim = slipped > 0 ? $"{slipped} tasks slipped" : "No tasks slipped",
            Comparison = "Tasks that slipped",
            Picture = slipped.ToString(),
            PictureSubtitle = "slipped",
        };
    }

    private InsightsChapter BuildDayShapeChapter(List<Event> events)
    {
        var byHour = events
            .GroupBy(e => DateTimeOffset.Parse(e.At).Hour)
            .OrderBy(g => g.Key)
            .Select(g => (hour: g.Key, count: g.Count()))
            .ToList();

        var peakHour = byHour.Any() ? byHour.OrderByDescending(x => x.count).First().hour : -1;

        return new InsightsChapter
        {
            Id = "day_shape",
            Title = "Day shape",
            Number = peakHour >= 0 ? $"{peakHour}:00" : "—",
            Unit = "",
            Claim = peakHour >= 0 ? $"Most active around {peakHour}:00" : "No activity",
            Comparison = "Activity by hour of day",
            Picture = "",
            PictureSubtitle = "",
        };
    }

    private InsightsChapter BuildAiChapter(List<Event> events)
    {
        var aiEvents = events.Count(e => e.Kind == EntryKind.GenAI);
        var aiDays = events.Where(e => e.Kind == EntryKind.GenAI).Select(e => DateTimeOffset.Parse(e.At).Date).Distinct().Count();

        return new InsightsChapter
        {
            Id = "ai",
            Title = "AI",
            Number = aiEvents.ToString(),
            Unit = "sessions",
            Claim = aiEvents > 0 ? $"{aiEvents} AI sessions across {aiDays} days" : "No AI usage",
            Comparison = "Claude Code sessions",
            Picture = aiEvents.ToString(),
            PictureSubtitle = "AI sessions",
        };
    }

    private int CalculateStreak(List<Event> events)
    {
        if (!events.Any()) return 0;

        var dates = events.Select(e => DateTimeOffset.Parse(e.At).Date).Distinct().OrderByDescending(d => d).ToList();
        var streak = 1;
        var expected = dates[0];

        for (int i = 1; i < dates.Count; i++)
        {
            if (dates[i] == expected.AddDays(-1))
            {
                streak++;
                expected = dates[i];
            }
            else
            {
                break;
            }
        }

        return streak;
    }
}

public sealed class InsightsChapter
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Claim { get; set; } = string.Empty;
    public string Comparison { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;
    public string PictureSubtitle { get; set; } = string.Empty;
}