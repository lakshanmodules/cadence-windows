using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Model;
using Cadence.Core.Time;

namespace Cadence.App.Panel
{
    /// <summary>
    /// Sample panel data for testing and preview.
    /// </summary>
    public static class PanelSpecimens
    {
        /// <summary>
        /// Generate sample plan tasks for today.
        /// </summary>
        public static List<PlanTask> GenerateSampleTasks()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return new List<PlanTask>
            {
                new PlanTask
                {
                    Id = Ulid.NewGuid(),
                    Description = "Ship retry budget for capture path",
                    Resolved = true,
                    CreatedAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(9, 0)), TimeSpan.Zero)
                },
                new PlanTask
                {
                    Id = Ulid.NewGuid(),
                    Description = "Review ACME-482913",
                    Resolved = false,
                    CreatedAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(10, 30)), TimeSpan.Zero)
                },
                new PlanTask
                {
                    Id = Ulid.NewGuid(),
                    Description = "Daily stand-up",
                    Resolved = false,
                    CreatedAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(11, 0)), TimeSpan.Zero)
                },
            };
        }

        /// <summary>
        /// Generate sample entries for the panel.
        /// </summary>
        public static List<LedgerEvent> GenerateSampleEntries()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return new List<LedgerEvent>
            {
                new LedgerEvent
                {
                    Id = Ulid.NewGuid(),
                    Day = today,
                    PrevHash = "0",
                    EventHash = "sample-1",
                    OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(9, 41)), TimeSpan.Zero),
                    Origin = "github",
                    Kind = "event",
                    Type = "merge",
                    PayloadJson = "{\"description\":\"Merged ACME-4821 retry fix\"}"
                },
                new LedgerEvent
                {
                    Id = Ulid.NewGuid(),
                    Day = today,
                    PrevHash = "sample-1",
                    EventHash = "sample-2",
                    OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(10, 12)), TimeSpan.Zero),
                    Origin = "self",
                    Kind = "event",
                    Type = "review",
                    PayloadJson = "{\"description\":\"Reviewed design doc v2\"}"
                },
                new LedgerEvent
                {
                    Id = Ulid.NewGuid(),
                    Day = today,
                    PrevHash = "sample-2",
                    EventHash = "sample-3",
                    OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(11, 45)), TimeSpan.Zero),
                    Origin = "agent",
                    Kind = "event",
                    Type = "initiative",
                    PayloadJson = "{\"description\":\"Investigated checkout flakiness\"}"
                },
            };
        }

        /// <summary>
        /// Generate sample panel day label.
        /// </summary>
        public static string GenerateDayLabel()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return $"{today.DayOfWeek} {today.Day} {today.Month}";
        }

        /// <summary>
        /// Generate sample hint text.
        /// </summary>
        public static string GenerateHint()
        {
            return "Ctrl+Shift+C to log from anywhere";
        }
    }
}