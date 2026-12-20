using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Recap
{
    /// <summary>
    /// Data model for the Recap view. Provides day summaries and narratives.
    /// </summary>
    public class RecapModel
    {
        private readonly LedgerProjector _projector;
        private readonly DayStory _dayStory;

        public RecapModel(LedgerProjector projector, DayStory dayStory)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _dayStory = dayStory ?? throw new ArgumentNullException(nameof(dayStory));
        }

        /// <summary>
        /// Get recap for a specific day.
        /// </summary>
        public DayRecap GetDayRecap(DateOnly day)
        {
            var events = _projector.GetEventsForDay(day);

            if (events.Count == 0)
            {
                return new DayRecap
                {
                    Day = day,
                    Narrative = "No activity logged for this day.",
                    EntryCount = 0,
                    TaskCount = 0,
                    CompletedCount = 0
                };
            }

            var planned = events.Where(e => e.Type == "plan.add").ToList();
            var resolved = events.Where(e => e.Type == "task.resolve").ToList();
            var merged = events.Where(e => e.Type == "merge").ToList();
            var reviewed = events.Where(e => e.Type == "review").ToList();

            var narrative = _dayStory.Words(day, events);

            return new DayRecap
            {
                Day = day,
                Narrative = narrative,
                EntryCount = events.Count,
                TaskCount = planned.Count,
                CompletedCount = resolved.Count,
                MergedCount = merged.Count,
                ReviewedCount = reviewed.Count
            };
        }

        /// <summary>
        /// Get recaps for a date range.
        /// </summary>
        public List<DayRecap> GetRecapsForRange(DateOnly start, DateOnly end)
        {
            var recaps = new List<DayRecap>();
            var current = start;

            while (current <= end)
            {
                recaps.Add(GetDayRecap(current));
                current = current.AddDays(1);
            }

            return recaps;
        }

        /// <summary>
        /// Get weekly recap.
        /// </summary>
        public WeeklyRecap GetWeeklyRecap(DateOnly weekStart)
        {
            var weekEnd = weekStart.AddDays(6);
            var dayRecaps = GetRecapsForRange(weekStart, weekEnd);

            var totalEntries = dayRecaps.Sum(r => r.EntryCount);
            var totalTasks = dayRecaps.Sum(r => r.TaskCount);
            var totalCompleted = dayRecaps.Sum(r => r.CompletedCount);
            var totalMerged = dayRecaps.Sum(r => r.MergedCount);
            var totalReviewed = dayRecaps.Sum(r => r.ReviewedCount);

            var activeDays = dayRecaps.Count(r => r.EntryCount > 0);

            return new WeeklyRecap
            {
                WeekStart = weekStart,
                WeekEnd = weekEnd,
                DayRecaps = dayRecaps,
                TotalEntries = totalEntries,
                TotalTasks = totalTasks,
                TotalCompleted = totalCompleted,
                TotalMerged = totalMerged,
                TotalReviewed = totalReviewed,
                ActiveDays = activeDays,
                CompletionRate = totalTasks > 0 ? (double)totalCompleted / totalTasks * 100 : 0
            };
        }

        /// <summary>
        /// Get monthly recap.
        /// </summary>
        public MonthlyRecap GetMonthlyRecap(int year, int month)
        {
            var monthStart = new DateOnly(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var dayRecaps = GetRecapsForRange(monthStart, monthEnd);

            var totalEntries = dayRecaps.Sum(r => r.EntryCount);
            var totalTasks = dayRecaps.Sum(r => r.TaskCount);
            var totalCompleted = dayRecaps.Sum(r => r.CompletedCount);
            var totalMerged = dayRecaps.Sum(r => r.MergedCount);
            var totalReviewed = dayRecaps.Sum(r => r.ReviewedCount);

            var activeDays = dayRecaps.Count(r => r.EntryCount > 0);

            return new MonthlyRecap
            {
                Year = year,
                Month = month,
                DayRecaps = dayRecaps,
                TotalEntries = totalEntries,
                TotalTasks = totalTasks,
                TotalCompleted = totalCompleted,
                TotalMerged = totalMerged,
                TotalReviewed = totalReviewed,
                ActiveDays = activeDays,
                CompletionRate = totalTasks > 0 ? (double)totalCompleted / totalTasks * 100 : 0
            };
        }
    }

    public class DayRecap
    {
        public DateOnly Day { get; set; }
        public string Narrative { get; set; } = string.Empty;
        public int EntryCount { get; set; }
        public int TaskCount { get; set; }
        public int CompletedCount { get; set; }
        public int MergedCount { get; set; }
        public int ReviewedCount { get; set; }
        public double CompletionRate => TaskCount > 0 ? (double)CompletedCount / TaskCount * 100 : 0;
    }

    public class WeeklyRecap
    {
        public DateOnly WeekStart { get; set; }
        public DateOnly WeekEnd { get; set; }
        public List<DayRecap> DayRecaps { get; set; } = new();
        public int TotalEntries { get; set; }
        public int TotalTasks { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalMerged { get; set; }
        public int TotalReviewed { get; set; }
        public int ActiveDays { get; set; }
        public double CompletionRate { get; set; }
    }

    public class MonthlyRecap
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<DayRecap> DayRecaps { get; set; } = new();
        public int TotalEntries { get; set; }
        public int TotalTasks { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalMerged { get; set; }
        public int TotalReviewed { get; set; }
        public int ActiveDays { get; set; }
        public double CompletionRate { get; set; }
    }
}