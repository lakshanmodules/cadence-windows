using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Model;

namespace Cadence.App.Insights
{
    /// <summary>
    /// Data model for the Insights view. Provides charts and metrics.
    /// </summary>
    public class InsightsModel : INotifyPropertyChanged
    {
        private readonly LedgerProjector _projector;
        private ObservableCollection<PlanCompletionPoint> _planCompletion = new();
        private ObservableCollection<DayLengthPoint> _dayLengths = new();
        private ObservableCollection<FamilyDistribution> _familyDistribution = new();
        private int _streakDays;

        public InsightsModel(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public ObservableCollection<PlanCompletionPoint> PlanCompletion
        {
            get => _planCompletion;
            set { _planCompletion = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DayLengthPoint> DayLengths
        {
            get => _dayLengths;
            set { _dayLengths = value; OnPropertyChanged(); }
        }

        public ObservableCollection<FamilyDistribution> FamilyDistribution
        {
            get => _familyDistribution;
            set { _familyDistribution = value; OnPropertyChanged(); }
        }

        public int StreakDays
        {
            get => _streakDays;
            set { _streakDays = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Refresh insights from the ledger.
        /// </summary>
        public void Refresh()
        {
            var events = _projector.GetAllEvents();
            
            // Plan completion over time
            PlanCompletion = new ObservableCollection<PlanCompletionPoint>(
                CalculatePlanCompletion(events)
            );

            // Day lengths
            DayLengths = new ObservableCollection<DayLengthPoint>(
                CalculateDayLengths(events)
            );

            // Family distribution
            FamilyDistribution = new ObservableCollection<FamilyDistribution>(
                CalculateFamilyDistribution(events)
            );

            // Streak
            StreakDays = CalculateStreak(events);

            OnPropertyChanged(nameof(HasData));
        }

        public bool HasData => PlanCompletion.Count > 0;

        private List<PlanCompletionPoint> CalculatePlanCompletion(List<LedgerEvent> events)
        {
            var points = new List<PlanCompletionPoint>();
            var byDay = events.GroupBy(e => e.Day).OrderBy(g => g.Key);

            foreach (var day in byDay)
            {
                var planned = day.Count(e => e.Type == "plan.add");
                var resolved = day.Count(e => e.Type == "task.resolve");
                var completion = planned > 0 ? (double)resolved / planned * 100 : 0;

                points.Add(new PlanCompletionPoint
                {
                    Date = day.Key,
                    CompletionPercent = (int)completion,
                });
            }

            return points;
        }

        private List<DayLengthPoint> CalculateDayLengths(List<LedgerEvent> events)
        {
            var points = new List<DayLengthPoint>();
            var byDay = events.GroupBy(e => e.Day).OrderBy(g => g.Key);

            foreach (var day in byDay)
            {
                var first = day.Min(e => e.OccurredAt);
                var last = day.Max(e => e.OccurredAt);
                var hours = (last - first).TotalHours;

                points.Add(new DayLengthPoint
                {
                    Date = day.Key,
                    Hours = (int)hours,
                });
            }

            return points;
        }

        private List<FamilyDistribution> CalculateFamilyDistribution(List<LedgerEvent> events)
        {
            var total = events.Count;
            if (total == 0) return new List<FamilyDistribution>();

            var families = new Dictionary<string, int>();
            foreach (var e in events)
            {
                var family = GetFamily(e);
                families[family] = families.GetValueOrDefault(family, 0) + 1;
            }

            return families.Select(kv => new FamilyDistribution
            {
                Family = kv.Key,
                Count = kv.Value,
                Percent = (int)((double)kv.Value / total * 100),
            }).OrderByDescending(f => f.Count).ToList();
        }

        private static string GetFamily(LedgerEvent e)
        {
            return e.Type switch
            {
                "merge" => "Delivery",
                "review" => "Reviews",
                "initiative" => "Initiative",
                "note" => "Found",
                _ => "Other",
            };
        }

        private int CalculateStreak(List<LedgerEvent> events)
        {
            if (events.Count == 0) return 0;

            var days = events.Select(e => e.Day).Distinct().OrderByDescending(d => d).ToList();
            int streak = 0;
            var current = days[0];

            foreach (var day in days)
            {
                if (day == current)
                {
                    streak++;
                    current = current.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class PlanCompletionPoint
    {
        public DateOnly Date { get; set; }
        public int CompletionPercent { get; set; }
    }

    public class DayLengthPoint
    {
        public DateOnly Date { get; set; }
        public int Hours { get; set; }
    }

    public class FamilyDistribution
    {
        public string Family { get; set; } = string.Empty;
        public int Count { get; set; }
        public int Percent { get; set; }
    }
}