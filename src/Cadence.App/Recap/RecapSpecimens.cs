using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Recap
{
    /// <summary>
    /// Sample recap data for testing and preview.
    /// </summary>
    public static class RecapSpecimens
    {
        /// <summary>
        /// Generate a sample day recap for today.
        /// </summary>
        public static DayRecap GenerateTodayRecap()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return new DayRecap
            {
                Day = today,
                Narrative = "You started the day at 09:41 with a merge of the ACME-4821 retry fix. By 11:03 you had three tasks planned and you shipped one. The review of the design doc took you to midday, and the daily stand-up closed the morning. You logged a checkout investigation at 11:45 and finished with a code review at 12:30 — a full day, well balanced.",
                EntryCount = 5,
                TaskCount = 3,
                CompletedCount = 2,
                MergedCount = 1,
                ReviewedCount = 2
            };
        }

        /// <summary>
        /// Generate a sample day recap for yesterday.
        /// </summary>
        public static DayRecap GenerateYesterdayRecap()
        {
            var yesterday = DateOnly.FromDateTime(DateTime.Now).AddDays(-1);

            return new DayRecap
            {
                Day = yesterday,
                Narrative = "A lighter day. You merged the auth fix for ACME-4820 early, spent the morning reviewing the metrics collector refactor, and wrapped up with a planning session for ACME-482913.",
                EntryCount = 3,
                TaskCount = 2,
                CompletedCount = 1,
                MergedCount = 1,
                ReviewedCount = 1
            };
        }

        /// <summary>
        /// Generate a sample week recap.
        /// </summary>
        public static WeeklyRecap GenerateWeekRecap()
        {
            var weekStart = DateOnly.FromDateTime(DateTime.Now).StartOfWeek();

            return new WeeklyRecap
            {
                WeekStart = weekStart,
                WeekEnd = weekStart.AddDays(6),
                TotalEntries = 18,
                TotalTasks = 12,
                TotalCompleted = 9,
                TotalMerged = 5,
                TotalReviewed = 7,
                ActiveDays = 5,
                CompletionRate = 75.0
            };
        }

        /// <summary>
        /// Generate a sample month recap.
        /// </summary>
        public static MonthlyRecap GenerateMonthRecap()
        {
            var today = DateTime.Now;

            return new MonthlyRecap
            {
                Year = today.Year,
                Month = today.Month,
                TotalEntries = 82,
                TotalTasks = 45,
                TotalCompleted = 38,
                TotalMerged = 22,
                TotalReviewed = 31,
                ActiveDays = 18,
                CompletionRate = 84.4
            };
        }

        /// <summary>
        /// Generate sample day words for a specific day.
        /// </summary>
        public static List<string> GenerateDayWords(DateOnly day)
        {
            return new List<string>
            {
                "\"Retry budget for capture path\" — shipped, unblocks the flaky checkout",
                "\"Reviewed design doc v2\" — found two gaps in the metrics schema",
                "\"Investigated checkout flakiness\" — narrowed to a single race condition",
            };
        }
    }
}