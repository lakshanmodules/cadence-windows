using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Recap
{
    /// <summary>
    /// Recaps the day, week, or month.
    /// </summary>
    public class Recap
    {
        private readonly RecapModel _model;

        public Recap(RecapModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Generate a day recap narrative.
        /// </summary>
        public string GenerateDayNarrative(DateOnly day)
        {
            var recap = _model.GetDayRecap(day);
            return recap.Narrative;
        }

        /// <summary>
        /// Generate a week recap narrative.
        /// </summary>
        public string GenerateWeekNarrative(DateOnly weekStart)
        {
            var recap = _model.GetWeeklyRecap(weekStart);
            
            if (recap.ActiveDays == 0)
                return "No activity logged this week.";

            var parts = new List<string>
            {
                $"You logged {recap.TotalEntries} entries over {recap.ActiveDays} days."
            };

            if (recap.TotalTasks > 0)
            {
                parts.Add($"You planned {recap.TotalTasks} tasks and completed {recap.TotalCompleted} ({recap.CompletionRate:F0}%).");
            }

            if (recap.TotalMerged > 0)
            {
                parts.Add($"You merged {recap.TotalMerged} pull requests.");
            }

            if (recap.TotalReviewed > 0)
            {
                parts.Add($"You reviewed {recap.TotalReviewed} items.");
            }

            return string.Join(" ", parts);
        }

        /// <summary>
        /// Generate a month recap narrative.
        /// </summary>
        public string GenerateMonthNarrative(int year, int month)
        {
            var recap = _model.GetMonthlyRecap(year, month);
            
            if (recap.ActiveDays == 0)
                return "No activity logged this month.";

            var parts = new List<string>
            {
                $"You logged {recap.TotalEntries} entries over {recap.ActiveDays} days in {new DateTime(year, month, 1):MMMM}."
            };

            if (recap.TotalTasks > 0)
            {
                parts.Add($"You planned {recap.TotalTasks} tasks and completed {recap.TotalCompleted} ({recap.CompletionRate:F0}%).");
            }

            if (recap.TotalMerged > 0)
            {
                parts.Add($"You merged {recap.TotalMerged} pull requests.");
            }

            if (recap.TotalReviewed > 0)
            {
                parts.Add($"You reviewed {recap.TotalReviewed} items.");
            }

            return string.Join(" ", parts);
        }

        /// <summary>
        /// Get the best day of the week.
        /// </summary>
        public DayRecap GetBestDay(DateOnly weekStart)
        {
            var recap = _model.GetWeeklyRecap(weekStart);
            
            return recap.DayRecaps
                .OrderByDescending(r => r.EntryCount)
                .ThenByDescending(r => r.CompletedCount)
                .First();
        }

        /// <summary>
        /// Get the best day of the month.
        /// </summary>
        public DayRecap GetBestDay(int year, int month)
        {
            var recap = _model.GetMonthlyRecap(year, month);
            
            return recap.DayRecaps
                .OrderByDescending(r => r.EntryCount)
                .ThenByDescending(r => r.CompletedCount)
                .First();
        }

        /// <summary>
        /// Compare two weeks.
        /// </summary>
        public WeekComparison CompareWeeks(DateOnly week1Start, DateOnly week2Start)
        {
            var week1 = _model.GetWeeklyRecap(week1Start);
            var week2 = _model.GetWeeklyRecap(week2Start);

            return new WeekComparison
            {
                Week1 = week1,
                Week2 = week2,
                EntryDelta = week2.TotalEntries - week1.TotalEntries,
                TaskDelta = week2.TotalTasks - week1.TotalTasks,
                CompletedDelta = week2.TotalCompleted - week1.TotalCompleted,
                MergedDelta = week2.TotalMerged - week1.TotalMerged,
                ReviewedDelta = week2.TotalReviewed - week1.TotalReviewed,
            };
        }
    }

    public class WeekComparison
    {
        public WeeklyRecap Week1 { get; set; } = null!;
        public WeeklyRecap Week2 { get; set; } = null!;
        public int EntryDelta { get; set; }
        public int TaskDelta { get; set; }
        public int CompletedDelta { get; set; }
        public int MergedDelta { get; set; }
        public int ReviewedDelta { get; set; }
    }
}