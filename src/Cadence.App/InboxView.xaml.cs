using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using UserControl = System.Windows.Controls.UserControl;
using MessageBox = System.Windows.Forms.MessageBox;
using Cadence.Core;
using System.Windows.Media;
using Cadence.Core.Day;
using Cadence.Core.Store;
using Cadence.Core.Model;
using Cadence.Core.Time;
using Cadence.App.State;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// View-model for one inbox entry row.
/// </summary>
public sealed class InboxEntryViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public SolidColorBrush FamilyColor { get; set; } = TodayView.FamilyBrush("ColorInk3");
}

/// <summary>
/// Inbox view — proposed entries waiting for accept or dismiss.
/// Matches macOS CadenceUI/Inbox/InboxView.swift + InboxScreen.
/// </summary>
public partial class InboxView : UserControl
{
    private readonly StoreDb _store;
    private readonly AppWriter _writer;

    public InboxView(StoreDb store, AppWriter writer)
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
        var entries = context.Found.Where(e => e.Status == EntryStatus.Proposed).ToList();

        var vms = entries.Select(e => new InboxEntryViewModel
        {
            Id = e.Id.ToString(),
            Title = e.Description,
            Line = $"Proposed by {e.Origin} · {e.Day}",
            Origin = e.Origin.ToString(),
            FamilyColor = FamilyColor(e.Family),
        }).ToList();

        InboxItems.ItemsSource = vms;

        // Empty / accept all states
        var hasAny = vms.Count > 0;
        EmptyInbox.Visibility = hasAny ? Visibility.Collapsed : Visibility.Visible;
        AcceptAllButton.Visibility = hasAny ? Visibility.Visible : Visibility.Collapsed;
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

    // --- Button handlers ---
    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        var occurredAt = DateTimeOffset.UtcNow;
        await _writer.Apply("editEntry", new Dictionary<string, object?>
        {
            ["entryId"] = vm.Id,
            ["newDescription"] = vm.Title,
            ["day"] = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd"),
            ["occurredAt"] = occurredAt,
        });
        Refresh();
    }

    private async void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        var occurredAt = DateTimeOffset.UtcNow;
        // Dismiss = mark as resolved/dropped via editEntry with empty description
        await _writer.Apply("editEntry", new Dictionary<string, object?>
        {
            ["entryId"] = vm.Id,
            ["newDescription"] = null,
            ["day"] = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd"),
            ["occurredAt"] = occurredAt,
        });
        Refresh();
    }

    private async void Accept_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        var occurredAt = DateTimeOffset.UtcNow;
        // Accept = log the entry through the writer
        await _writer.Apply("log", new Dictionary<string, object?>
        {
            ["text"] = vm.Title,
            ["day"] = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd"),
            ["occurredAt"] = occurredAt,
        });
        Refresh();
    }

    private async void AcceptAll_Click(object sender, RoutedEventArgs e)
    {
        var occurredAt = DateTimeOffset.UtcNow;
        var today = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd");
        foreach (var vm in InboxItems.ItemsSource.OfType<InboxEntryViewModel>().ToList())
        {
            await _writer.Apply("log", new Dictionary<string, object?>
            {
                ["text"] = vm.Title,
                ["day"] = today,
                ["occurredAt"] = occurredAt,
            });
        }
        Refresh();
    }
}
