using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cadence.App.State;
using Cadence.Core.Day;
using Cadence.Core.Model;
using Cadence.Core.Time;
using Cadence.Core.Store;
using Cadence.Core.Proof;
using UserControl = System.Windows.Controls.UserControl;
using CheckBox = System.Windows.Controls.CheckBox;
using Button = System.Windows.Controls.Button;

namespace Cadence.App;

/// <summary>
/// Wrap-up sheet — review tasks, seal the day.
/// Matches macOS CadenceUI/Sheets/WrapUpSheet.swift.
/// </summary>
public partial class WrapUpSheet : UserControl
{
    private readonly AppState _state;
    private readonly ObservableCollection<TaskItemViewModel> _tasks = new();
    private int _currentStep = 1;
    private string? _selectedReason;

    public WrapUpSheet(AppState state)
    {
        _state = state;
        InitializeComponent();

        TaskList.ItemsSource = _tasks;

        LoadTasks();
        UpdateStepIndicator();
    }

    private void LoadTasks()
    {
        var today = LocalDate.TodayIn(TimeZoneInfo.Local);
        var events = _state.Store.ReadLedger(today);

        // Load all open tasks
        var taskEvents = events.Where(e => e.Type == "task.add" || e.Type == "plan.add").ToList();
        foreach (var evt in taskEvents)
        {
            var task = Cadence.Core.Model.PlanTask.FromJson(evt.Data);
            if (task.Status == "open")
            {
                _tasks.Add(new TaskItemViewModel { Task = task });
            }
        }
    }

    private void UpdateStepIndicator()
    {
        StepIndicator.Text = _currentStep switch
        {
            1 => "Step 1 of 3: Review your tasks",
            2 => "Step 2 of 3: Add reasons for changes",
            3 => "Step 3 of 3: Seal your day",
            _ => "Step 1 of 3: Review your tasks"
        };
    }

    private void TaskCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.DataContext is TaskItemViewModel vm)
        {
            vm.IsChecked = checkBox.IsChecked == true;
        }
    }

    private void ReasonChip_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            _selectedReason = button.Tag?.ToString();
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        var window = Window.GetWindow(this);
        window?.Close();
    }

    private async void SealDay_Click(object sender, RoutedEventArgs e)
    {
        var today = LocalDate.TodayIn(TimeZoneInfo.Local);

        // Update task statuses
        foreach (var vm in _tasks)
        {
            if (vm.IsChecked == true)
            {
                vm.Task.Status = "done";
            }
        }

        // Commit task updates
        await _state.Apply("planCommit", new Dictionary<string, object?>
        {
            ["day"] = today,
            ["tasks"] = _tasks.Select(t => t.Task).ToList(),
            ["occurredAt"] = DateTimeOffset.UtcNow,
        });

        // Generate stand-up text
        var standUpText = GenerateStandUpText(today);

        // Seal the day
        await _state.Apply("seal", new Dictionary<string, object?>
        {
            ["day"] = today,
            ["occurredAt"] = DateTimeOffset.UtcNow,
            ["standUp"] = standUpText,
        });

        var window = Window.GetWindow(this);
        window?.Close();
    }

    private string GenerateStandUpText(string day)
    {
        var events = _state.Store.ReadLedger(day);
        var taskEvents = events.Where(e => e.Type == "task.add" || e.Type == "plan.add").ToList();

        var completed = 0;
        var deferred = 0;
        var blocked = 0;

        foreach (var evt in taskEvents)
        {
            var task = Cadence.Core.Model.PlanTask.FromJson(evt.Data);
            switch (task.Status)
            {
                case "done":
                    completed++;
                    break;
                case "deferred":
                    deferred++;
                    break;
                case "blocked":
                    blocked++;
                    break;
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Completed {completed} task(s)");
        if (deferred > 0) sb.AppendLine($"Deferred {deferred} task(s)");
        if (blocked > 0) sb.AppendLine($"Blocked on {blocked} task(s)");

        return sb.ToString();
    }

    public class TaskItemViewModel
    {
        public Cadence.Core.Model.PlanTask Task { get; set; } = null!;
        public bool IsChecked { get; set; }
    }
}