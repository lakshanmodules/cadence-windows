using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using UserControl = System.Windows.Controls.UserControl;
using Application = System.Windows.Application;
using System.Windows.Media;
using Media = System.Windows.Media;
using Cadence.Core;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Cadence.Core.Time;
using Cadence.App.State;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// View-model for one log day group.
/// </summary>
public sealed class LogDayViewModel
{
    public string Day { get; set; } = string.Empty;
    public string? History { get; set; }
    public List<LogEntryViewModel> Entries { get; set; } = new();
}

/// <summary>
/// View-model for one log entry row.
/// </summary>
public sealed class LogEntryViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Ticket { get; set; }
    public string Origin { get; set; } = string.Empty;
    public Cadence.Core.Family Family { get; set; } = Cadence.Core.Family.Delivery;
    public SolidColorBrush FamilyColor { get; set; } = TodayView.FamilyBrush("ColorInk3");
    public bool AfterWrapUp { get; set; }
}

/// <summary>
/// Log view — everything, newest first, grouped by day, with search and kind/origin chips.
/// Matches macOS CadenceUI/Log/LogView.swift + LogScreen.
/// </summary>
public partial class LogView : UserControl
{
    private readonly StoreDb _store;
    private readonly AppWriter _writer;
    private string _filterText = string.Empty;
    private Cadence.Core.Family? _filterFamily;
    private Cadence.Core.EntryOrigin? _filterOrigin;

    public LogView(StoreDb store, AppWriter writer)
    {
        InitializeComponent();
        _store = store;
        _writer = writer;
        Refresh();
    }

    public void Refresh()
    {
        var now = DateTimeOffset.UtcNow;
        var context = DayContextReader.Read(_store, null, now);
        var events = _store.ReadLedger();

        // Build entry view models from entry.created events
        var entryEvents = events.Where(e => e.Type == "entry.created")
            .OrderByDescending(e => DateTimeOffset.Parse(e.At)).ToList();

        var allEntries = entryEvents.Select(e =>
        {
            var payload = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(e.PayloadJson);
            var title = payload.TryGetProperty("title", out var t) ? t.GetString() ?? string.Empty : string.Empty;
            var familyStr = payload.TryGetProperty("family", out var f) ? f.GetString() : null;
            var family = ParseFamily(familyStr);
            var ticket = payload.TryGetProperty("ticket", out var tk) && tk.ValueKind != System.Text.Json.JsonValueKind.Null
                ? tk.GetProperty("key").GetString() : null;
            var afterSeal = payload.TryGetProperty("after_seal", out var as_) && as_.GetBoolean();

            return new LogEntryViewModel
            {
                Id = e.Id.ToString(),
                Time = DateTimeOffset.Parse(e.At).ToString("HH:mm"),
                Title = title,
                Ticket = ticket,
                Origin = e.Origin.ToString(),
                Family = family,
                FamilyColor = FamilyColor(family),
                AfterWrapUp = afterSeal,
            };
        }).ToList();

        // Apply filters
        var filtered = ApplyFilters(allEntries);

        // Group by day (newest first)
        var byDay = filtered.GroupBy(e => e.Time.Substring(0, 0) == "" ? "" : GetDayForEntry(e, events))
            .OrderByDescending(g => g.Key)
            .Select(g => new LogDayViewModel
            {
                Day = FormatDay(g.Key),
                Entries = g.ToList(),
            }).ToList();

        LogDays.ItemsSource = byDay;

        // Empty states
        var hasAny = allEntries.Count > 0;
        var hasShown = filtered.Count > 0;
        EmptyNothingLogged.Visibility = hasAny == false ? Visibility.Visible : Visibility.Collapsed;
        EmptyNothingMatches.Visibility = (hasAny && !hasShown) ? Visibility.Visible : Visibility.Collapsed;
    }

    private string GetDayForEntry(LogEntryViewModel entry, List<Cadence.Core.Store.Event> events)
    {
        var ev = events.FirstOrDefault(e => e.Id.ToString() == entry.Id);
        return ev?.Day ?? string.Empty;
    }

    private List<LogEntryViewModel> ApplyFilters(List<LogEntryViewModel> entries)
    {
        var result = entries.AsEnumerable();
        if (!string.IsNullOrEmpty(_filterText))
        {
            var ft = _filterText.ToLowerInvariant();
            result = result.Where(e =>
                e.Title.ToLowerInvariant().Contains(ft) ||
                (e.Ticket != null && e.Ticket.ToLowerInvariant().Contains(ft)) ||
                e.Origin.ToLowerInvariant().Contains(ft));
        }
        if (_filterFamily.HasValue)
            result = result.Where(e => e.Family == _filterFamily.Value);
        if (_filterOrigin.HasValue)
            result = result.Where(e => e.Origin.Equals(_filterOrigin.Value.ToString(), StringComparison.OrdinalIgnoreCase));
        return result.ToList();
    }

    private static Cadence.Core.Family ParseFamily(string? familyStr)
    {
        return familyStr switch
        {
            "delivery" => Cadence.Core.Family.Delivery,
            "review" => Cadence.Core.Family.Review,
            "initiative" => Cadence.Core.Family.Initiative,
            "ownership" => Cadence.Core.Family.Ownership,
            "leadership" => Cadence.Core.Family.Leadership,
            "ai" => Cadence.Core.Family.Ai,
            _ => Cadence.Core.Family.Delivery,
        };
    }

    private static string FormatDay(string date)
    {
        if (DateTime.TryParse(date, out var d))
        {
            var today = DateTime.Today;
            if (d.Date == today) return "Today";
            if (d.Date == today.AddDays(-1)) return "Yesterday";
            return d.ToString("dddd, MMMM d");
        }
        return date;
    }

    private static SolidColorBrush FamilyColor(Cadence.Core.Family family)
    {
        return family switch
        {
            Cadence.Core.Family.Delivery => TodayView.FamilyBrush("ColorFamilyDelivery"),
            Cadence.Core.Family.Review => TodayView.FamilyBrush("ColorFamilyReview"),
            Cadence.Core.Family.Initiative => TodayView.FamilyBrush("ColorFamilyInitiative"),
            Cadence.Core.Family.Ownership => TodayView.FamilyBrush("ColorFamilyOwnership"),
            Cadence.Core.Family.Leadership => TodayView.FamilyBrush("ColorFamilyLeadership"),
            Cadence.Core.Family.Ai => TodayView.FamilyBrush("ColorFamilyAI"),
            _ => TodayView.FamilyBrush("ColorInk3"),
        };
    }

    // --- Search ---
    private void LogSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        _filterText = LogSearch.Text ?? string.Empty;
        Refresh();
    }

    // --- Filter chips ---
    private void ChipAll_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = null;
        _filterOrigin = null;
        Refresh();
        UpdateChipStates();
    }

    private void ChipDelivery_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = Cadence.Core.Family.Delivery;
        _filterOrigin = null;
        Refresh();
        UpdateChipStates();
    }

    private void ChipReviews_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = Cadence.Core.Family.Review;
        _filterOrigin = null;
        Refresh();
        UpdateChipStates();
    }

    private void ChipInitiative_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = Cadence.Core.Family.Initiative;
        _filterOrigin = null;
        Refresh();
        UpdateChipStates();
    }

    private void ChipCollected_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = null;
        _filterOrigin = Cadence.Core.EntryOrigin.Collected;
        Refresh();
        UpdateChipStates();
    }

    private void ChipSelf_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = null;
        _filterOrigin = Cadence.Core.EntryOrigin.Self;
        Refresh();
        UpdateChipStates();
    }

    private void ChipAgent_Click(object sender, RoutedEventArgs e)
    {
        _filterFamily = null;
        _filterOrigin = Cadence.Core.EntryOrigin.Agent;
        Refresh();
        UpdateChipStates();
    }

    private void UpdateChipStates()
    {
        // Highlight active chip by font weight
        var family = _filterFamily;
        var origin = _filterOrigin;

        SetChip(ChipAll, family == null && origin == null);
        SetChip(ChipDelivery, family == Cadence.Core.Family.Delivery);
        SetChip(ChipReviews, family == Cadence.Core.Family.Review);
        SetChip(ChipInitiative, family == Cadence.Core.Family.Initiative);
        SetChip(ChipCollected, origin == Cadence.Core.EntryOrigin.Collected);
        SetChip(ChipSelf, origin == Cadence.Core.EntryOrigin.Self);
        SetChip(ChipAgent, origin == Cadence.Core.EntryOrigin.Agent);
    }

    private static void SetChip(Button chip, bool active)
    {
        chip.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
        chip.Foreground = active
            ? (Media.SolidColorBrush)Application.Current.FindResource("TextPrimary")
            : (Media.SolidColorBrush)Application.Current.FindResource("TextSecondary");
    }
}
