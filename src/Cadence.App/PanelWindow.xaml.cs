using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using System.Windows.Input;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using Cadence.Core;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Cadence.Core.Time;
using Cadence.App.State;
using StoreDb = Cadence.Core.Store.Store;

namespace Cadence.App;

/// <summary>
/// Panel window — the floating panel that answers and takes a tick.
/// Matches macOS CadenceUI/Panel/PanelWindow.swift.
/// </summary>
public partial class PanelWindow : Window
{
    private readonly AppState _state;
    private string _today => Cadence.Core.Time.LocalDate.Today();

    public class PlanItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public bool Done { get; set; }
    }

    public class EntryItemViewModel
    {
        public string Time { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public ObservableCollection<PlanItemViewModel> PlanItems { get; } = new();
    public ObservableCollection<EntryItemViewModel> EntryItems { get; } = new();

    public PanelWindow(AppState state)
    {
        InitializeComponent();
        _state = state;

        PlanItemsList.ItemsSource = PlanItems;
        EntryItemsList.ItemsSource = EntryItems;

        // Subscribe to state changes
        _state.PropertyChanged += OnStateChanged;

        Refresh();
    }

    private void OnStateChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppState.Story))
            Refresh();
    }

    private void Refresh()
    {
        PlanItems.Clear();
        EntryItems.Clear();

        var story = _state.Story;
        var plan = story.State == Cadence.Core.Day.DayStory.DayState.StoreProblem
            ? new List<PlanTask>()
            : _state.Story == null ? new List<PlanTask>() : GetPlanTasks();

        // Six-task cap: up to six tasks in plan order
        var capped = plan.Take(6).ToList();

        foreach (var task in capped)
        {
            PlanItems.Add(new PlanItemViewModel
            {
                Id = task.Id,
                Description = task.Description,
                Ticket = task.Ticket,
                Done = task.Status == "done",
            });
        }

        if (plan.Count > 6)
        {
            PlanItems.Add(new PlanItemViewModel
            {
                Description = $"{plan.Count - 6} more in Today",
                Ticket = null,
                Done = false,
            });
        }

        // Entries from today's log
        var events = _state.Store.ReadLedger(_today);
        var activityEvents = events.Where(e => e.Kind == Cadence.Core.EntryKind.Activity).ToList();

        foreach (var evt in activityEvents)
        {
            var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(evt.PayloadJson);
            EntryItems.Add(new EntryItemViewModel
            {
                Time = DateTimeOffset.Parse(evt.At).ToString("HH:mm"),
                Description = payload.TryGetProperty("description", out var d) ? d.GetString() ?? string.Empty : string.Empty,
            });
        }
    }

    private List<PlanTask> GetPlanTasks()
    {
        var today = _today;
        var events = _state.Store.ReadLedger(today);
        var tasks = new List<PlanTask>();

        foreach (var ev in events.Where(e => e.Type == "plan.add"))
        {
            var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(ev.PayloadJson);
            var description = payload.TryGetProperty("description", out var d) ? d.GetString() ?? string.Empty : string.Empty;
            var ticket = payload.TryGetProperty("ticket", out var tk) && tk.ValueKind != System.Text.Json.JsonValueKind.Null
                ? tk.GetString() : null;

            tasks.Add(new PlanTask
            {
                Id = ev.Id,
                Day = today,
                Description = description,
                Ticket = ticket,
                Status = "open",
            });
        }

        return tasks;
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Hide();
    }

    private async void CaptureInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        var text = CaptureInput.Text.Trim();
        if (string.IsNullOrEmpty(text))
            return;

        var occurredAt = DateTimeOffset.UtcNow;
        await _state.Apply("log", new Dictionary<string, object?>
        {
            ["text"] = text,
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
        });

        CaptureInput.Text = string.Empty;
        Cadence.App.SoundCues.CaptureSaved();
    }

    private async void PlanButton_Click(object sender, RoutedEventArgs e)
    {
        var text = CaptureInput.Text.Trim();
        if (string.IsNullOrEmpty(text))
            return;

        var occurredAt = DateTimeOffset.UtcNow;
        await _state.Apply("planAdd", new Dictionary<string, object?>
        {
            ["description"] = text,
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
            ["ticket"] = (string?)null,
            ["selfInitiated"] = true,
        });

        CaptureInput.Text = string.Empty;
        Cadence.App.SoundCues.PlanSet();
    }

    private async void SealButton_Click(object sender, RoutedEventArgs e)
    {
        var occurredAt = DateTimeOffset.UtcNow;
        await _state.Apply("seal", new Dictionary<string, object?>
        {
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
            ["reason"] = "wrap-up",
        });

        Cadence.App.SoundCues.DaySeal();
        Cadence.App.Notifications.Show("Cadence", "Day sealed — well done.");
    }

    private void DayOff_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Forms.MessageBox.Show("Day off: leave / sick / holiday — placeholder.", "Panel",
            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
    }

    private void OpenCadence_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        App.CurrentApp.ShowMainWindowPublic();
    }

    private void OpenInsights_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        App.CurrentApp.ShowMainWindowPublic();
        var mainWindow = System.Windows.Application.Current.Windows.OfType<WindowRoot>().FirstOrDefault();
        mainWindow?.NavigateTo("insights");
    }

    private void OpenRecap_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        App.CurrentApp.ShowMainWindowPublic();
        var mainWindow = System.Windows.Application.Current.Windows.OfType<WindowRoot>().FirstOrDefault();
        mainWindow?.NavigateTo("recap");
    }

    private void StandupButton_Click(object sender, RoutedEventArgs e)
    {
        var occurredAt = DateTimeOffset.UtcNow;
        _ = _state.Apply("standup", new Dictionary<string, object?>
        {
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
        });

        var headHash = _state.Store.GetHeadHash();
        var witness = Cadence.Core.Witness.Witness.Generate(headHash != null ? headHash : "0000000000000000");
        var events = _state.Store.ReadLedger(_today);
        var text = $"Stand-up for {_today}\nEvents: {events.Count}\nWitness: {witness}";

        System.Windows.Clipboard.SetText(text);
        Cadence.App.Notifications.Show("Cadence", "Stand-up copied to clipboard.");
    }
}
