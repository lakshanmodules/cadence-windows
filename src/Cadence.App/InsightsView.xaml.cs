using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using UserControl = System.Windows.Controls.UserControl;
using Application = System.Windows.Application;
using Media = System.Windows.Media;
using Cadence.Core;
using Cadence.Core.Charts;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Cadence.Core.Time;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// View-model for one insights chapter card.
/// </summary>
public sealed class InsightsChapterViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Trend { get; set; } = string.Empty; // "up", "down", or empty
    public string Claim { get; set; } = string.Empty;
    public string Comparison { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;
    public string PictureSubtitle { get; set; } = string.Empty;
    public bool ShowTable { get; set; }
}

/// <summary>
/// Insights view — chapters with big numbers, claims, comparisons and pictures.
/// Matches macOS CadenceUI/Insights/InsightsView.swift.
/// </summary>
public partial class InsightsView : UserControl
{
    private readonly StoreDb _store;
    private string _range = "week";

    public InsightsView(StoreDb store)
    {
        InitializeComponent();
        _store = store;
        Refresh();
        UpdateRangeButtons();
    }

    public void Refresh()
    {
        var now = DateTimeOffset.UtcNow;
        var context = DayContextReader.Read(_store, null, now);
        var events = _store.ReadLedger();

        // Week activity chart — last 7 local days, oldest → newest.
        var weekDays = WeekActivity.LastNDays(events, 7, DateTimeOffset.Now);
        WeekChart.Days = weekDays
            .Select(d => new WeekDay { Label = WeekDayLabel(d.Day), Value = d.Count })
            .ToList();

        // Consistency heatmap — last 12 weeks (84 days), oldest → newest, one cell per day.
        var consistencyDays = WeekActivity.LastNDays(events, 84, DateTimeOffset.Now);
        ConsistencyChart.Days = consistencyDays
            .Select(d =>
            {
                var level = WeekActivity.HeatmapLevel(d.Count);
                return new CalendarDay
                {
                    Date = DateTime.Parse(d.Day, System.Globalization.CultureInfo.InvariantCulture),
                    Label = ConsistencyLabel(d.Day, d.Count),
                    Level = level,
                    Color = HeatmapBrush(level),
                };
            })
            .ToList();

        // Streak road — current consecutive-day streak (an open today doesn't break it).
        var streak = ChartFigures.CurrentStreak(events, DateTimeOffset.Now);
        StreakChart.StreakDays = streak;
        StreakChart.TargetDays = Math.Max(7, streak);

        // Day shape — activity by hour of day.
        DayShapeView.Hours = ChartFigures.ActivityByHour(events)
            .Select(h => new HourActivity { Hour = h.Hour, Level = h.Count })
            .ToList();

        // AI count tiles — Claude Code sessions and workdays with AI.
        var aiEvents = events.Where(e => e.Kind == EntryKind.GenAI).ToList();
        var aiSessions = aiEvents.Count;
        var aiDays = aiEvents.Select(e => e.Day).Distinct().Count();
        AiTilesView.Items = new List<CountTile>
        {
            new() { Value = aiSessions.ToString(), Label = "Claude Code sessions" },
            new() { Value = aiDays.ToString(), Label = aiDays == 1 ? "Workday with AI" : "Workdays with AI" },
        };

        // Delivery split — self-initiated vs assigned plan work.
        var (selfInitiated, assigned) = ChartFigures.PlanTaskSplit(events);
        SplitBarView.LeftValue = selfInitiated;
        SplitBarView.RightValue = assigned;
        SplitBarView.LeftLabel = "Self";
        SplitBarView.RightLabel = "Assigned";

        // Slip reasons — why tasks slipped, most frequent first.
        var slipCounts = ChartFigures.SlipReasonCounts(events);
        var maxSlips = slipCounts.Count > 0 ? slipCounts[0].Count : 1;
        SlipReasonsView.Reasons = slipCounts
            .Select(s => new SlipReasonItem
            {
                Reason = s.Reason,
                Count = s.Count,
                Width = (double)s.Count / maxSlips * 250,
                Color = SlipReasonBrush(s.Reason),
            })
            .ToList();

        // Beyond the plan — beyond-the-plan work stacked by kind over the last 14 days.
        StrataView.Layers = ChartFigures.BeyondPlanByDay(events, 14, DateTimeOffset.Now)
            .Select(d => new Stratum
            {
                Name = d.Day,
                Values = d.Counts.Select(c => (double)c).ToList(),
            })
            .ToList();

        var items = context.Found;
        var merged = items.Count(e => e.Kind == EntryKind.PullRequest);
        var reviews = items.Count(e => e.Kind == EntryKind.Review);
        var dayLength = items.Count(e => e.Kind == EntryKind.Activity);
        var beyond = items.Count(e => e.Family == Family.Initiative || e.Family == Family.Ownership || e.Family == Family.Leadership);

        var chapters = new List<InsightsChapterViewModel>
        {
            new()
            {
                Label = "Delivery",
                Number = merged > 0 ? merged.ToString() : "—",
                Unit = "PRs",
                Trend = merged > 0 ? "up" : "",
                Claim = merged > 0 ? "You have merged pull requests this week" : "Merged pull requests this week",
                Comparison = "Merged pull requests this week",
                Picture = merged > 0 ? merged.ToString() : "—",
                PictureSubtitle = "PRs",
            },
            new()
            {
                Label = "Reviews",
                Number = reviews > 0 ? reviews.ToString() : "—",
                Unit = "reviews",
                Trend = reviews > 0 ? "up" : "",
                Claim = reviews > 0 ? "You have given code and document reviews this week" : "Code and document reviews this week",
                Comparison = "Code and document reviews this week",
                Picture = reviews > 0 ? reviews.ToString() : "—",
                PictureSubtitle = "reviews",
            },
            new()
            {
                Label = "Day length",
                Number = dayLength > 0 ? $"{dayLength}h" : "—",
                Unit = "",
                Trend = dayLength > 0 ? "up" : "",
                Claim = dayLength > 0 ? "First activity to now this week" : "Starts with your first input",
                Comparison = "First to last activity this week",
                Picture = dayLength > 0 ? $"{dayLength}h" : "—",
                PictureSubtitle = "hours",
            },
            new()
            {
                Label = "Beyond the plan",
                Number = beyond > 0 ? beyond.ToString() : "—",
                Unit = "",
                Trend = beyond > 0 ? "up" : "",
                Claim = beyond > 0 ? "You also logged self-started work this week" : "Meetings, mentoring and incidents",
                Comparison = "Meetings, mentoring and incidents this week",
                Picture = beyond > 0 ? beyond.ToString() : "—",
                PictureSubtitle = "other things",
            },
        };

        InsightsChapters.ItemsSource = chapters;
        EmptyState.Visibility = chapters.All(c => c.Number == "—") ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Short label for a week-chart bar, e.g. "Mon", "Tue".</summary>
    private static string WeekDayLabel(string dayKey)
    {
        if (DateTime.TryParse(dayKey, out var d))
            return d.ToString("ddd", System.Globalization.CultureInfo.InvariantCulture);
        return dayKey;
    }

    /// <summary>Tooltip for a consistency-heatmap cell, e.g. "Oct 3, 2026 — 4 entries".</summary>
    private static string ConsistencyLabel(string dayKey, int count)
    {
        var dateText = DateTime.TryParse(dayKey, out var d)
            ? d.ToString("MMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture)
            : dayKey;
        return count == 0
            ? $"{dateText} — no activity"
            : $"{dateText} — {count} {(count == 1 ? "entry" : "entries")}";
    }

    /// <summary>
    /// Maps heatmap level 0–4 to a brush: track gray when empty, then increasing
    /// intensity of the brand green as activity grows.
    /// </summary>
    private static Media.SolidColorBrush HeatmapBrush(int level)
    {
        if (level <= 0)
            return (Media.SolidColorBrush)Application.Current.FindResource("ColorTrack");

        var good = ((Media.SolidColorBrush)Application.Current.FindResource("ColorGood")).Color;
        double opacity = level switch
        {
            1 => 0.30,
            2 => 0.55,
            3 => 0.80,
            _ => 1.0,
        };
        return new Media.SolidColorBrush(
            Media.Color.FromArgb((byte)(opacity * 255), good.R, good.G, good.B));
    }

    /// <summary>Color for a slip-reason bar; known reasons map to family colors.</summary>
    private static Media.SolidColorBrush SlipReasonBrush(string reason)
    {
        var key = reason.ToLowerInvariant() switch
        {
            "blocked" => "ColorFamilyReview",
            "deprioritized" or "deprioritised" => "ColorFamilyOwnership",
            "overflow" => "ColorWarn",
            "wrongestimate" or "wrong estimate" => "ColorFamilyInitiative",
            _ => "ColorInk3",
        };
        return (Media.SolidColorBrush)Application.Current.FindResource(key);
    }

    private void UpdateRangeButtons()
    {
        SetRangeButton(RangeWeek, _range == "week");
        SetRangeButton(RangeMonth, _range == "month");
        SetRangeButton(RangeCycle, _range == "cycle");
    }

    private static void SetRangeButton(Button btn, bool active)
    {
        btn.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
        btn.Background = active ? (Media.SolidColorBrush)Application.Current.FindResource("AccentColor") : null;
        btn.Foreground = active
            ? (Media.SolidColorBrush)Application.Current.FindResource("TextPrimary")
            : (Media.SolidColorBrush)Application.Current.FindResource("TextSecondary");
    }

    private void RangeWeek_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _range = "week";
        UpdateRangeButtons();
        Refresh();
    }

    private void RangeMonth_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _range = "month";
        UpdateRangeButtons();
        Refresh();
    }

    private void RangeCycle_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _range = "cycle";
        UpdateRangeButtons();
        Refresh();
    }
}
