using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Insights
{
    /// <summary>
    /// Tracks milestones and achievements.
    /// </summary>
    public class MilestoneTracker
    {
        private readonly LedgerProjector _projector;
        private readonly List<Milestone> _milestones;

        public MilestoneTracker(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _milestones = InsightsSpecimens.GenerateMilestoneData();
        }

        /// <summary>
        /// Get all milestones.
        /// </summary>
        public List<Milestone> GetMilestones()
        {
            return _milestones;
        }

        /// <summary>
        /// Get achieved milestones.
        /// </summary>
        public List<Milestone> GetAchievedMilestones()
        {
            return _milestones.Where(m => m.Achieved).ToList();
        }

        /// <summary>
        /// Get pending milestones.
        /// </summary>
        public List<Milestone> GetPendingMilestones()
        {
            return _milestones.Where(m => !m.Achieved).ToList();
        }

        /// <summary>
        /// Check if a milestone is achieved based on current data.
        /// </summary>
        public bool CheckMilestone(Milestone milestone)
        {
            if (milestone.Achieved)
                return true;

            var allEvents = _projector.GetAllEvents();

            return milestone.Title switch
            {
                "10-day streak" => CalculateStreak(allEvents) >= 10,
                "30-day streak" => CalculateStreak(allEvents) >= 30,
                "50 tasks resolved" => CountResolvedTasks(allEvents) >= 50,
                "100 tasks resolved" => CountResolvedTasks(allEvents) >= 100,
                _ => false
            };
        }

        /// <summary>
        /// Update milestone statuses based on current data.
        /// </summary>
        public void UpdateMilestones()
        {
            foreach (var milestone in _milestones)
            {
                if (!milestone.Achieved && CheckMilestone(milestone))
                {
                    milestone.Achieved = true;
                    milestone.AchievedDate = DateOnly.FromDateTime(DateTime.Now);
                }
            }
        }

        /// <summary>
        /// Get progress toward a pending milestone.
        /// </summary>
        public MilestoneProgress GetProgress(Milestone milestone)
        {
            var allEvents = _projector.GetAllEvents();

            return milestone.Title switch
            {
                "10-day streak" => new MilestoneProgress
                {
                    Current = CalculateStreak(allEvents),
                    Target = 10
                },
                "30-day streak" => new MilestoneProgress
                {
                    Current = CalculateStreak(allEvents),
                    Target = 30
                },
                "50 tasks resolved" => new MilestoneProgress
                {
                    Current = CountResolvedTasks(allEvents),
                    Target = 50
                },
                "100 tasks resolved" => new MilestoneProgress
                {
                    Current = CountResolvedTasks(allEvents),
                    Target = 100
                },
                _ => new MilestoneProgress { Current = 0, Target = 0 }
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

        private int CountResolvedTasks(List<LedgerEvent> events)
        {
            return events.Count(e => e.Type == "task.resolve");
        }
    }

    public class MilestoneProgress
    {
        public int Current { get; set; }
        public int Target { get; set; }
        public double Percent => Target > 0 ? (double)Current / Target * 100 : 0;
    }
}