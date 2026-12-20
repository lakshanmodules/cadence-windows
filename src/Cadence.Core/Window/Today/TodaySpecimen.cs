using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

using Cadence.Core.Model;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Sample today data for testing and preview.
    /// </summary>
    public static class TodaySpecimen
    {
        /// <summary>
        /// Generate sample events for today.
        /// </summary>
        public static List<LedgerEvent> GenerateSampleEvents()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var events = new List<LedgerEvent>();

            events.Add(new LedgerEvent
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
            });

            events.Add(new LedgerEvent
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
            });

            events.Add(new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = today,
                PrevHash = "sample-2",
                EventHash = "sample-3",
                OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(11, 3)), TimeSpan.Zero),
                Origin = "self",
                Kind = "event",
                Type = "plan.add",
                PayloadJson = "{\"description\":\"Ship retry budget for capture path\"}"
            });

            events.Add(new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = today,
                PrevHash = "sample-3",
                EventHash = "sample-4",
                OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(11, 45)), TimeSpan.Zero),
                Origin = "agent",
                Kind = "event",
                Type = "initiative",
                PayloadJson = "{\"description\":\"Investigated checkout flakiness\"}"
            });

            events.Add(new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = today,
                PrevHash = "sample-4",
                EventHash = "sample-5",
                OccurredAt = new DateTimeOffset(today.ToDateTime(new TimeOnly(12, 30)), TimeSpan.Zero),
                Origin = "self",
                Kind = "event",
                Type = "note",
                PayloadJson = "{\"description\":\"Daily stand-up\"}"
            });

            return events;
        }

        /// <summary>
        /// Generate sample plan tasks.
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
    }
}