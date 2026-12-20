using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UserControl = System.Windows.Controls.UserControl;
using Cadence.Core;
using Cadence.Core.Config;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Cadence.Core.Time;
using Cadence.App.State;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// View-model for one plan task row in Today's plan card.
/// </summary>
public sealed class TodayPlanTaskViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Ticket { get; set; }
    public string? Reason { get; set; }
    public bool IsDone { get; set; }
    public SolidColorBrush PebbleColor { get; set; } = TodayView.PebbleBrush();
}

/// <summary>
/// View-model for one found entry row in Today's Found card.
/// </summary>
public sealed class TodayFoundViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public SolidColorBrush FamilyColor { get; set; } = TodayView.FamilyBrush("ColorInk3");
}

/// <summary>
/// A colour world for a day state (matches macOS CadenceWorld).
/// </summary>
public sealed class ColorWorld
{
    public string Name { get; }
    public SolidColorBrush Bg { get; }
    public SolidColorBrush Ink { get; }

    public ColorWorld(string name, SolidColorBrush bg, SolidColorBrush ink)
    {
        Name = name;
        Bg = bg;
        Ink = ink;
    }
}

/// <summary>
/// Today view — hero (day story), plan vs done, metrics, Found today, log field.
/// Matches macOS CadenceUI/Window/Today/TodayView.swift + TodayContent/TodayHero/PlanCard/MetricCardView/FoundCard/LogCard.
/// </summary>
public partial class TodayView : UserControl
{
    private readonly StoreDb _store;
    private readonly AppWriter _writer;
    private string _today => Cadence.Core.Time.LocalDate.TodayIn(TimeZoneInfo.Local);

    // Brushes bound from XAML via code-behind (set in Refresh)
    private SolidColorBrush _worldBgBrush = WorldBrush("ColorCard");
    private SolidColorBrush _worldInkBrush = WorldBrush("ColorInk");

    public TodayView(StoreDb store, AppWriter writer)
    {
        InitializeComponent();
        _store = store;
        _writer = writer;
        Refresh();
    }

    internal static SolidColorBrush WorldBrush(string key)
    {
        return (SolidColorBrush)System.Windows.Application.Current.FindResource(key);
    }

    internal static SolidColorBrush PebbleBrush()
    {
        return (SolidColorBrush)System.Windows.Application.Current.FindResource("ColorTrack");
    }

    internal static SolidColorBrush FamilyBrush(string key)
    {
        return (SolidColorBrush)System.Windows.Application.Current.FindResource(key);
    }

    public void Refresh()
    {
        var now = DateTimeOffset.UtcNow;
        var context = DayContextReader.Read(_store, _today, now);
        var input = context.StoryInput(now);
        var story = new DayStory(input);

        // --- Hero: day color world ---
        var world = TodayWorldFor(story.State);
        _worldBgBrush = world.Bg;
        _worldInkBrush = world.Ink;

        // Kicker: date + first activity + on call
        var kickerParts = new List<string> { TodayFormatLongDate(input.Date) };
        kickerParts.Add(story.Headline);
        KickerText.Text = string.Join(", ", kickerParts);
        KickerText.Foreground = _worldInkBrush;

        // Headline
        HeadlineText.Text = story.Headline;
        HeadlineText.Foreground = _worldInkBrush;

        // Sentence
        SentenceText.Text = story.Sentence;
        SentenceText.Foreground = _worldInkBrush;

        // Day status + pills
        var isSealed = input.SealedAt != null;
        DayStatusText.Text = isSealed ? "Sealed" : "Open";
        DayStatusText.Foreground = isSealed
            ? FamilyBrush("ColorGood")
            : _worldInkBrush;

        // Layout-based visibility (matches macOS TodayLayout, derived from DayStory state)
        var layout = DeriveLayout(story.State);
        switch (layout)
        {
            case LayoutState.FirstRun:
                FirstRunCard.Visibility = Visibility.Visible;
                FailureCard.Visibility = Visibility.Collapsed;
                YesterdayCard.Visibility = Visibility.Collapsed;
                PlanDoneGrid.Visibility = Visibility.Collapsed;
                ActionButtonsPanel.Visibility = Visibility.Collapsed;
                break;
            case LayoutState.StoreProblem:
                FailureCard.Visibility = Visibility.Visible;
                FirstRunCard.Visibility = Visibility.Collapsed;
                YesterdayCard.Visibility = Visibility.Collapsed;
                PlanDoneGrid.Visibility = Visibility.Collapsed;
                ActionButtonsPanel.Visibility = Visibility.Collapsed;
                break;
            case LayoutState.YesterdayOpen:
                YesterdayCard.Visibility = Visibility.Visible;
                FirstRunCard.Visibility = Visibility.Collapsed;
                FailureCard.Visibility = Visibility.Collapsed;
                PlanDoneGrid.Visibility = Visibility.Collapsed;
                ActionButtonsPanel.Visibility = Visibility.Visible;
                break;
            default: // Full, unplanned, day off
                YesterdayCard.Visibility = Visibility.Collapsed;
                FirstRunCard.Visibility = Visibility.Collapsed;
                FailureCard.Visibility = Visibility.Collapsed;
                PlanDoneGrid.Visibility = Visibility.Visible;
                ActionButtonsPanel.Visibility = Visibility.Visible;
                break;
        }

        // --- Plan vs done ---
        var plan = context.Plan;
        var done = plan.Count(t => t.Status == "done");
        var pct = plan.Count == 0 ? 0 : (int)(done * 100.0 / plan.Count);

        PlanCountText.Text = plan.Count == 0 ? "—" : $"{plan.Count} task{(plan.Count != 1 ? "s" : "")}";
        DoneCountText.Text = done.ToString();
        PlanDetailText.Text = $"{pct}% of plan complete";
        DoneDetailText.Text = $"{done} of {plan.Count} resolved";

        // Plan task rows with pebbles
        var planVms = plan.Select(t => new TodayPlanTaskViewModel
        {
            Id = t.Id,
            Title = t.Description,
            Ticket = t.Ticket,
            Reason = t.Status == "slipped" ? (t.SlipReason?.ToString() ?? "slipped") : null,
            IsDone = t.Status == "done",
            PebbleColor = PebbleColorFor(t.Status),
        }).ToList();
        PlanItems.ItemsSource = planVms;

        // --- Metrics (all four: delivery, reviews, day length, beyond the plan) ---
        var items = context.Found;
        var merged = items.Count(e => e.Kind == EntryKind.PullRequest);
        var reviews = items.Count(e => e.Kind == EntryKind.Review);
        var dayLength = items.Count(e => e.Kind == EntryKind.Activity);
        var beyond = items.Count(e => e.Family == Family.Initiative || e.Family == Family.Ownership || e.Family == Family.Leadership);

        DeliveryValue.Text = merged > 0 ? merged.ToString() : "—";
        DeliverySentence.Text = merged > 0 ? "You have merged pull requests today" : "Merged pull requests today";
        ReviewsValue.Text = reviews > 0 ? reviews.ToString() : "—";
        ReviewsSentence.Text = reviews > 0 ? "You have given code and document reviews today" : "Code and document reviews today";
        DayLengthValue.Text = dayLength > 0 ? $"{dayLength}h" : "—";
        DayLengthSentence.Text = dayLength > 0 ? "First activity to now" : "Starts with your first input";
        BeyondValue.Text = beyond > 0 ? beyond.ToString() : "—";
        BeyondSentence.Text = beyond > 0 ? "You also logged self-started work" : "Meetings, mentoring and incidents";

        // --- Found today ---
        var found = items.Where(e => e.Status == EntryStatus.Accepted && e.Family != Family.Presence && e.Family != Family.Ai).ToList();
        FoundItems.ItemsSource = found.Select(e => new TodayFoundViewModel
        {
            Title = e.Description,
            Origin = e.Origin.ToString(),
            FamilyColor = FamilyColor(e.Family),
        }).ToList();
        NoFoundText.Visibility = found.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        // Apply hero brushes
        ApplyHeroBrushes();
    }

    private void ApplyHeroBrushes()
    {
        var heroBorder = FindVisualChild<Border>(this, b => b.Name == "HeroBorder");
        if (heroBorder != null)
            heroBorder.Background = _worldBgBrush;

        KickerText.Foreground = _worldInkBrush;
        HeadlineText.Foreground = _worldInkBrush;
        SentenceText.Foreground = _worldInkBrush;
    }

    private static T? FindVisualChild<T>(DependencyObject obj, Func<T, bool>? predicate = null) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        {
            var child = VisualTreeHelper.GetChild(obj, i);
            if (child is T t && (predicate == null || predicate(t)))
                return t;
            var found = FindVisualChild(child, predicate);
            if (found != null) return found;
        }
        return null;
    }

    private static ColorWorld TodayWorldFor(DayStory.DayState state)
    {
        return state switch
        {
            DayStory.DayState.FirstRun or DayStory.DayState.FirstSync or DayStory.DayState.Learning => new ColorWorld("lilac", WorldBrush("ColorWorldLilac"), WorldBrush("ColorWorldLilacInk")),
            DayStory.DayState.Morning or DayStory.DayState.Planned => new ColorWorld("butter", WorldBrush("ColorWorldButter"), WorldBrush("ColorWorldButterInk")),
            DayStory.DayState.InRhythm or DayStory.DayState.MoreThanUsual => new ColorWorld("coral", WorldBrush("ColorWorldCoral"), WorldBrush("ColorWorldCoralInk")),
            DayStory.DayState.FewerThanUsual or DayStory.DayState.Weekend => new ColorWorld("sage", WorldBrush("ColorWorldSage"), WorldBrush("ColorWorldSageInk")),
            DayStory.DayState.PlanSettled => new ColorWorld("mint", WorldBrush("ColorWorldMint"), WorldBrush("ColorWorldMintInk")),
            DayStory.DayState.WrapUpDue => new ColorWorld("rose", WorldBrush("ColorWorldRose"), WorldBrush("ColorWorldRoseInk")),
            DayStory.DayState.Sealed or DayStory.DayState.EditedAfterWrapUp => new ColorWorld("forest", WorldBrush("ColorWorldForest"), WorldBrush("ColorWorldForestInk")),
            DayStory.DayState.YesterdayOpen or DayStory.DayState.ClosedUnsealed => new ColorWorld("plum", WorldBrush("ColorWorldPlum"), WorldBrush("ColorWorldPlumInk")),
            DayStory.DayState.OnCall => new ColorWorld("teal", WorldBrush("ColorWorldTeal"), WorldBrush("ColorWorldTealInk")),
            DayStory.DayState.Leave or DayStory.DayState.Sick or DayStory.DayState.Holiday => new ColorWorld("sky", WorldBrush("ColorWorldSky"), WorldBrush("ColorWorldSkyInk")),
            DayStory.DayState.Paused or DayStory.DayState.SourceBehind or DayStory.DayState.NothingLogged => new ColorWorld("stone", WorldBrush("ColorWorldStone"), WorldBrush("ColorWorldStoneInk")),
            DayStory.DayState.StoreProblem => new ColorWorld("ink", WorldBrush("ColorWorldInk"), WorldBrush("ColorWorldInkInk")),
            _ => new ColorWorld("stone", WorldBrush("ColorWorldStone"), WorldBrush("ColorWorldStoneInk")),
        };
    }

    /// <summary>
    /// Derives the Today layout from the day story state (matches macOS TodayLayout).
    /// </summary>
    private enum LayoutState
    {
        FirstRun,
        StoreProblem,
        YesterdayOpen,
        Full,
    }

    private static LayoutState DeriveLayout(DayStory.DayState state)
    {
        return state switch
        {
            DayStory.DayState.FirstRun or DayStory.DayState.FirstSync or DayStory.DayState.Learning => LayoutState.FirstRun,
            DayStory.DayState.StoreProblem => LayoutState.StoreProblem,
            DayStory.DayState.YesterdayOpen or DayStory.DayState.ClosedUnsealed => LayoutState.YesterdayOpen,
            _ => LayoutState.Full,
        };
    }

    private static SolidColorBrush PebbleColorFor(string status)
    {
        return status switch
        {
            "done" => FamilyBrush("ColorAccentDanger"),
            "slipped" => System.Windows.Media.Brushes.Transparent,
            "dropped" => FamilyBrush("ColorInk3"),
            _ => FamilyBrush("ColorTrack"),
        };
    }

    private static SolidColorBrush FamilyColor(Family family)
    {
        return family switch
        {
            Family.Delivery => FamilyBrush("ColorFamilyDelivery"),
            Family.Review => FamilyBrush("ColorFamilyReview"),
            Family.Initiative => FamilyBrush("ColorFamilyInitiative"),
            Family.Ownership => FamilyBrush("ColorFamilyOwnership"),
            Family.Leadership => FamilyBrush("ColorFamilyLeadership"),
            Family.Ai => FamilyBrush("ColorFamilyAI"),
            _ => FamilyBrush("ColorInk3"),
        };
    }

    private static string TodayFormatLongDate(string date)
    {
        if (DateTime.TryParse(date, out var d))
            return d.ToString("dddd, MMMM d, yyyy");
        return date;
    }

    // --- Action handlers ---
    private void BackToTodayButton_Click(object sender, RoutedEventArgs e)
    {
        Refresh();
    }

    private void ReopenDayButton_Click(object sender, RoutedEventArgs e)
    {
        // Reopen a sealed day by removing the seal event — placeholder
        var today = _today;
        var events = _store.ReadLedger(today);
        var seal = events.LastOrDefault(e => e.Type == "day.sealed");
        if (seal != null)
        {
            // Can't delete from ledger easily; just refresh and show open state
            Refresh();
        }
    }

    private void SeeEverythingButton_Click(object sender, RoutedEventArgs e)
    {
        var root = Window.GetWindow(this) as WindowRoot;
        root?.NavigateTo("log");
    }

    private void PlanYourDayButton_Click(object sender, RoutedEventArgs e)
    {
        var root = Window.GetWindow(this) as WindowRoot;
        // Open plan via the main window — navigate to today (plan card is on Today)
        root?.NavigateTo("today");
    }

    private async void WrapUpButton_Click(object sender, RoutedEventArgs e)
    {
        var occurredAt = DateTimeOffset.UtcNow;
        await _writer.Apply("seal", new Dictionary<string, object?>
        {
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
            ["reason"] = "wrap-up",
        });
        Refresh();
        Cadence.App.SoundCues.DaySeal();
        Cadence.App.Notifications.Show("Cadence", "Day sealed — well done.");
    }

    private void NotWorkingButton_Click(object sender, RoutedEventArgs e)
    {
        // Mark day as leave — placeholder: navigate to settings to set day off
        var root = Window.GetWindow(this) as WindowRoot;
        root?.NavigateTo("settings");
    }
}
