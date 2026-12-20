using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using UserControl = System.Windows.Controls.UserControl;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using Cadence.Core;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Store;
using Cadence.Core.Time;
using Cadence.App.State;
using StoreDb = Cadence.Core.Store.Store;
using Button = System.Windows.Controls.Button;
using TaskStatus = Cadence.Core.Day.TaskStatus;

namespace Cadence.App;

/// <summary>
/// Panel window — the floating panel that answers and takes a tick.
/// Matches macOS CadenceUI/Panel/PanelWindow.swift.
/// </summary>
public partial class PanelWindow : Window
{
    private readonly AppState _state;
    private readonly PanelActions _panelActions;
    private string _today => Cadence.Core.Time.LocalDate.Today();

    // Tick undo hold
    private string? _pendingTickTaskId;
    private DispatcherTimer? _undoTimer;
    private int _tickCount;
    private int _plannedCount;

    public class PlanItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Ticket { get; set; }
        public bool Done { get; set; }
        public bool Tickable { get; set; }
        public bool Held { get; set; }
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
        _panelActions = new PanelActions
        {
            OpenWindow = section => OpenCadence(),
            OpenPlanSheet = () => OpenCadence(),
            OpenWrapUp = () => OpenCadence(),
            OpenRecap = () => OpenCadence(),
            OpenSettings = pane => OpenCadence(),
            SealAsEmpty = () => _ = SealAsEmpty(),
            OpenCapture = () => OpenCadence(),
        };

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

        // Build PanelInput from current state
        var story = _state.Story;
        var store = _state.Store;
        var today = _today;

        var plan = GetPlanTasks();
        var planContent = PanelContent.FromInput(new PanelInput
        {
            Story = story,
            Date = today,
            Plan = plan,
            Items = CountEntries(today),
            StartedAt = GetStartedAt(today),
            SealedAt = GetSealedAt(today),
            ReminderPassed = IsReminderPassed(),
            ShowsTempo = _state.TempoEnabled,
        });

        // Update header
        HeadlineText.Text = planContent.Headline;
        LineText.Text = planContent.Line;

        // Update note line
        if (planContent.Note != null)
        {
            NoteText.Text = planContent.Note.Text;
            NoteButton.Content = planContent.Note.Button switch
            {
                PanelContent.NoteButton.Resume => "Resume",
                PanelContent.NoteButton.Sources => "Sources",
                PanelContent.NoteButton.OpenCadence => "Open Cadence",
                _ => ""
            };
            NoteButton.Visibility = Visibility.Visible;
        }
        else
        {
            NoteText.Text = string.Empty;
            NoteButton.Visibility = Visibility.Collapsed;
        }

        // Update action button
        if (planContent.Action.HasValue)
        {
            ActionButton.Content = PanelActionTitles.Title(planContent.Action.Value);
            ActionButton.Visibility = Visibility.Visible;
        }
        else
        {
            ActionButton.Visibility = Visibility.Collapsed;
        }

        // Update day off button visibility
        DayOffButton.Visibility = planContent.ShowsDayOff ? Visibility.Visible : Visibility.Collapsed;

        // Update plan rows (six-task cap)
        _tickCount = 0;
        _plannedCount = planContent.PlanCount.Planned;

        foreach (var row in planContent.PlanRows)
        {
            PlanItems.Add(new PlanItemViewModel
            {
                Id = row.Id,
                Description = row.Title,
                Ticket = GetTicketForTask(row.Id),
                Done = row.Status == TaskStatus.Done,
                Tickable = row.Tickable,
                Held = row.Held,
            });
        }

        if (planContent.PlanMore > 0)
        {
            PlanItems.Add(new PlanItemViewModel
            {
                Description = $"{planContent.PlanMore} more in Today",
                Tickable = false,
            });
        }

        // Update entries
        var events = store.ReadLedger(today);
        var activityEvents = events.Where(e => e.Kind == Cadence.Core.EntryKind.Activity).ToList();

        foreach (var evt in activityEvents)
        {
            var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(evt.PayloadJson);
            EntryItems.Add(new EntryItemViewModel
            {
                Time = DateTimeOffset.Parse(evt.At).ToString("HH:mm"),
                Description = payload.TryGetProperty("title", out var t) ? t.GetString() ?? string.Empty : string.Empty,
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

    private string? GetTicketForTask(string taskId)
    {
        var events = _state.Store.ReadLedger(_today);
        var ev = events.FirstOrDefault(e => e.Id == taskId);
        if (ev == null) return null;

        var payload = Cadence.Core.CanonicalJson.Deserialize<System.Text.Json.JsonElement>(ev.PayloadJson);
        return payload.TryGetProperty("ticket", out var tk) && tk.ValueKind != System.Text.Json.JsonValueKind.Null
            ? tk.GetString() : null;
    }

    private int CountEntries(string day)
    {
        return _state.Store.ReadLedger(day).Count(e => e.Type == "entry.created");
    }

    private string? GetStartedAt(string day)
    {
        var events = _state.Store.ReadLedger(day);
        var first = events.OrderBy(e => e.Seq).FirstOrDefault();
        return first != null ? DateTimeOffset.Parse(first.At).ToString("HH:mm") : null;
    }

    private string? GetSealedAt(string day)
    {
        var events = _state.Store.ReadLedger(day);
        var seal = events.FirstOrDefault(e => e.Type == "day.seal");
        return seal != null ? DateTimeOffset.Parse(seal.At).ToString("HH:mm") : null;
    }

    private bool IsReminderPassed()
    {
        // Simplified: check if current time is past the reminder time
        var now = DateTimeOffset.Now;
        var reminderTime = TimeSpan.Parse("17:30"); // Default reminder time
        return now.TimeOfDay > reminderTime;
    }

    private async void TickTask_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string taskId)
            return;

        // Hold the tick for 4 seconds before writing
        _pendingTickTaskId = taskId;
        _tickCount++;

        // Show count banner
        TickUndoBanner.Visibility = Visibility.Visible;
        TickUndoText.Text = $"Logged, {_tickCount} of {_plannedCount}";

        // Start 4-second undo timer
        _undoTimer?.Stop();
        _undoTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(4)
        };
        _undoTimer.Tick += async (s, ev) =>
        {
            _undoTimer?.Stop();
            TickUndoBanner.Visibility = Visibility.Collapsed;

            if (_pendingTickTaskId != null)
            {
                var occurredAt = DateTimeOffset.UtcNow;
                await _state.Apply("resolve", new Dictionary<string, object?>
                {
                    ["taskId"] = _pendingTickTaskId,
                    ["day"] = _today,
                    ["occurredAt"] = occurredAt,
                });
                _pendingTickTaskId = null;
            }
        };
        _undoTimer.Start();
    }

    private void UndoTick_Click(object sender, RoutedEventArgs e)
    {
        // Cancel the pending tick
        _pendingTickTaskId = null;
        _tickCount = Math.Max(0, _tickCount - 1);
        TickUndoBanner.Visibility = Visibility.Collapsed;
        _undoTimer?.Stop();
    }

    private async void NoteButton_Click(object sender, RoutedEventArgs e)
    {
        // Handle note button actions (Resume, Sources, OpenCadence)
        var note = NoteButton.Content?.ToString();
        if (note == "Resume")
        {
            // Resume capture - would need CapturePause integration
            Cadence.App.Notifications.Show("Cadence", "Capture resumed.");
        }
        else if (note == "Sources")
        {
            OpenCadence();
        }
        else
        {
            OpenCadence();
        }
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
        if (e.Key == Key.Enter)
        {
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
        else if (e.Key == Key.Escape)
        {
            Hide();
        }
        else if (e.Key == Key.Up)
        {
            // Move selection up in plan list
            MovePlanSelection(-1);
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            // Move selection down in plan list
            MovePlanSelection(1);
            e.Handled = true;
        }
        else if (e.Key == Key.Space)
        {
            // Tick the selected plan item
            TickSelectedPlanItem();
            e.Handled = true;
        }
        else if (e.Key == Key.O && (Keyboard.Modifiers & ModifierKeys.Control) != 0)
        {
            // Ctrl+O opens the main window
            OpenCadence();
            e.Handled = true;
        }
    }

    private void MovePlanSelection(int direction)
    {
        // Simplified: just cycle through plan items (full implementation would use ListBox with selection)
        // For now, this is a placeholder that could be extended
    }

    private async void TickSelectedPlanItem()
    {
        // Simplified: tick the first open plan item
        // Full implementation would tick the currently selected item
        var plan = GetPlanTasks();
        var firstOpen = plan.FirstOrDefault(t => t.Status == "open");
        if (firstOpen != null)
        {
            var occurredAt = DateTimeOffset.UtcNow;
            await _state.Apply("resolve", new Dictionary<string, object?>
            {
                ["taskId"] = firstOpen.Id,
                ["day"] = _today,
                ["occurredAt"] = occurredAt,
            });
        }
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

    private async void DayOffButton_Click(object sender, RoutedEventArgs e)
    {
        var occurredAt = DateTimeOffset.UtcNow;
        await _state.Apply("declare", new Dictionary<string, object?>
        {
            ["day"] = _today,
            ["label"] = "sick",
            ["occurredAt"] = occurredAt,
        });

        Cadence.App.Notifications.Show("Cadence", "Day declared off.");
    }

    private void ActionButton_Click(object sender, RoutedEventArgs e)
    {
        // Run the panel's one action via PanelActions
        var story = _state.Story;
        var plan = GetPlanTasks();
        var open = plan.Count(t => t.Status == "open");

        var action = PanelActionChooser.Choose(story?.State, plan.Count, open, IsReminderPassed());
        if (action.HasValue)
        {
            _panelActions.Run(action.Value);
        }
    }

    private void OpenCadence()
    {
        Hide();
        App.CurrentApp.ShowMainWindowPublic();
    }

    private void OpenCadence_Click(object sender, RoutedEventArgs e)
    {
        OpenCadence();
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

    private async void StandupButton_Click(object sender, RoutedEventArgs e)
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

    private async System.Threading.Tasks.Task SealAsEmpty()
    {
        var occurredAt = DateTimeOffset.UtcNow;
        await _state.Apply("seal", new Dictionary<string, object?>
        {
            ["day"] = _today,
            ["occurredAt"] = occurredAt,
            ["reason"] = "empty day",
        });
    }
}