using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cadence.App.State;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Time;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Plan sheet — plan tasks with tick/undo.
/// Matches macOS CadenceUI/Sheets/PlanSheet.swift.
/// </summary>
public partial class PlanSheet : UserControl
{
    private readonly AppState _state;
    private readonly ObservableCollection<TaskItemViewModel> _carriedTasks = new();
    private readonly ObservableCollection<TaskItemViewModel> _suggestedTasks = new();
    private readonly ObservableCollection<TaskItemViewModel> _customTasks = new();

    public PlanSheet(AppState state)
    {
        _state = state;
        InitializeComponent();

        CarriedTasksList.ItemsSource = _carriedTasks;
        SuggestedTasksList.ItemsSource = _suggestedTasks;
        CustomTasksList.ItemsSource = _customTasks;

        LoadTasks();
        UpdatePlanSizeNote();
    }

    private void LoadTasks()
    {
        var today = LocalDate.TodayIn(TimeZoneInfo.Local);
        var events = _state.Store.ReadLedger(today);

        // Load carried tasks (from yesterday)
        var todayDate = DateTime.Parse(today);
        var yesterday = todayDate.AddDays(-1).ToString("yyyy-MM-dd");
        var yesterdayEvents = _state.Store.ReadLedger(yesterday);
        var carriedTaskEvents = yesterdayEvents.Where(e => e.Type == "plan.add").ToList();

        foreach (var evt in carriedTaskEvents)
        {
            var task = Cadence.Core.Model.PlanTask.FromJson(evt.Data);
            _carriedTasks.Add(new TaskItemViewModel
            {
                Task = task,
                Source = TaskSource.Carried
            });
        }

        // Load suggested tasks (placeholder - would come from suggestions engine)
        // For now, we'll skip suggestions

        // Load custom tasks (already added today)
        var customTaskEvents = events.Where(e => e.Type == "plan.add").ToList();
        foreach (var evt in customTaskEvents)
        {
            var task = Cadence.Core.Model.PlanTask.FromJson(evt.Data);
            _customTasks.Add(new TaskItemViewModel
            {
                Task = task,
                Source = TaskSource.Custom
            });
        }
    }

    private void UpdatePlanSizeNote()
    {
        var totalTasks = _carriedTasks.Count + _suggestedTasks.Count + _customTasks.Count;
        if (totalTasks >= 3 && totalTasks <= 5)
        {
            PlanSizeNote.Text = $"{totalTasks} tasks planned — good range";
        }
        else if (totalTasks < 3)
        {
            PlanSizeNote.Text = "You usually plan 3 to 5 tasks";
        }
        else
        {
            PlanSizeNote.Text = $"{totalTasks} tasks planned — consider fewer";
        }
    }

    private void NewTaskInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddTask();
            e.Handled = true;
        }
    }

    private void AddTask_Click(object sender, RoutedEventArgs e)
    {
        AddTask();
    }

    private void AddTask()
    {
        var text = NewTaskInput.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
            return;

        var task = new Cadence.Core.Model.PlanTask
        {
            Id = Guid.NewGuid().ToString("N")[..12],
            Description = text,
            Status = "open",
            IsSelfInitiated = true
        };

        _customTasks.Add(new TaskItemViewModel
        {
            Task = task,
            Source = TaskSource.Custom
        });

        NewTaskInput.Clear();
        UpdatePlanSizeNote();
    }

    private void DayOffCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        // Disable task inputs when day off is selected
        NewTaskInput.IsEnabled = false;
        StartDayButton.IsEnabled = false;
    }

    private void DayOffCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        // Re-enable task inputs
        NewTaskInput.IsEnabled = true;
        StartDayButton.IsEnabled = true;
    }

    private void Later_Click(object sender, RoutedEventArgs e)
    {
        // Close the sheet without committing
        var window = Window.GetWindow(this);
        window?.Close();
    }

    private async void StartDay_Click(object sender, RoutedEventArgs e)
    {
        if (DayOffCheckBox.IsChecked == true)
        {
            // Declare day off
            await _state.Apply("declare", new Dictionary<string, object?>
            {
                ["day"] = LocalDate.TodayIn(TimeZoneInfo.Local),
                ["label"] = "sick",
                ["occurredAt"] = DateTimeOffset.UtcNow,
            });
        }
        else
        {
            // Commit plan
            var allTasks = _carriedTasks.Select(t => t.Task)
                .Concat(_suggestedTasks.Select(t => t.Task))
                .Concat(_customTasks.Select(t => t.Task))
                .ToList();

            await _state.Apply("planCommit", new Dictionary<string, object?>
            {
                ["day"] = LocalDate.TodayIn(TimeZoneInfo.Local),
                ["tasks"] = allTasks,
                ["occurredAt"] = DateTimeOffset.UtcNow,
            });
        }

        var window = Window.GetWindow(this);
        window?.Close();
    }

    public class TaskItemViewModel
    {
        public Cadence.Core.Model.PlanTask Task { get; set; } = null!;
        public TaskSource Source { get; set; }
    }

    public enum TaskSource
    {
        Carried,
        Suggested,
        Custom
    }
}