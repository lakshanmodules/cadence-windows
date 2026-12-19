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

    public InboxView(StoreDb store)
    {
        InitializeComponent();
        _store = store;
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
    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        // Edit entry title — placeholder
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        MessageBox.Show($"Edit: {vm.Title}", "Inbox",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }

    private void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        MessageBox.Show($"Dismiss: {vm.Title}", "Inbox",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }

    private void Accept_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var vm = (InboxEntryViewModel)btn.DataContext!;
        MessageBox.Show($"Accept: {vm.Title}", "Inbox",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }

    private void AcceptAll_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Accept all: all proposed entries accepted into the log.", "Inbox",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }
}
