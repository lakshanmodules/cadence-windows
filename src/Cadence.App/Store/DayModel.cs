using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Time;

namespace Cadence.App.Store
{
    /// <summary>
    /// Data model for the Today view. Provides current day data.
    /// </summary>
    public class DayModel : INotifyPropertyChanged
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;
        private ObservableCollection<PlanTask> _planTasks = new();
        private ObservableCollection<LedgerEvent> _entries = new();
        private DayState _state;

        public DayModel(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; OnPropertyChanged(); Refresh(); }
        }

        public ObservableCollection<PlanTask> PlanTasks
        {
            get => _planTasks;
            set { _planTasks = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanCount)); OnPropertyChanged(nameof(CompletedCount)); }
        }

        public ObservableCollection<LedgerEvent> Entries
        {
            get => _entries;
            set { _entries = value; OnPropertyChanged(); OnPropertyChanged(nameof(EntryCount)); }
        }

        public DayState State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(); }
        }

        public int PlanCount => PlanTasks.Count;
        public int CompletedCount => PlanTasks.Count(t => t.Resolved);
        public int EntryCount => Entries.Count;
        public int CompletionPercent => PlanCount > 0 ? (int)((double)CompletedCount / PlanCount * 100) : 0;

        public string DayKicker => $"{CurrentDay.DayOfWeek} {CurrentDay.Day} {CurrentDay.Month}";
        public string DaySentence => $"You have logged {EntryCount} items";

        /// <summary>
        /// Refresh the day from the ledger.
        /// </summary>
        public void Refresh()
        {
            var events = _projector.GetEventsForDay(_currentDay);
            
            // Extract plan tasks
            PlanTasks = new ObservableCollection<PlanTask>(
                events
                    .Where(e => e.Type == "plan.add")
                    .Select(e => new PlanTask
                    {
                        Id = e.Id,
                        Description = ExtractDescription(e),
                        Resolved = false, // Simplified
                        CreatedAt = e.OccurredAt,
                    })
                    .ToList()
            );

            // Extract entries (all events for the day)
            Entries = new ObservableCollection<LedgerEvent>(
                events.OrderByDescending(e => e.OccurredAt)
            );

            // Determine state
            State = DetermineState(events);

            OnPropertyChanged(nameof(PlanCount));
            OnPropertyChanged(nameof(CompletedCount));
            OnPropertyChanged(nameof(EntryCount));
            OnPropertyChanged(nameof(CompletionPercent));
            OnPropertyChanged(nameof(DayKicker));
            OnPropertyChanged(nameof(DaySentence));
        }

        private DayState DetermineState(List<LedgerEvent> events)
        {
            if (events.Count == 0) return DayState.Empty;
            if (events.Any(e => e.Type == "day.sealed")) return DayState.Sealed;
            return DayState.Active;
        }

        private static string ExtractDescription(LedgerEvent e)
        {
            // Extract description from payload
            return e.Type switch
            {
                "plan.add" => "Plan task",
                _ => e.Type.Replace('.', ' ').Replace('_', ' ')
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public enum DayState
    {
        Empty,
        Active,
        Sealed,
    }
}