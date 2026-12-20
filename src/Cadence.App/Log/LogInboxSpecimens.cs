using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Log
{
    /// <summary>
    /// Sample log entries for testing and preview.
    /// </summary>
    public static class LogInboxSpecimens
    {
        /// <summary>
        /// Generate sample log events for the last 7 days.
        /// </summary>
        public static List<LedgerEvent> GenerateSampleEvents()
        {
            var events = new List<LedgerEvent>();
            var today = DateOnly.FromDateTime(DateTime.Now);

            // Day 1 (today): 5 entries
            var day1 = today;
            events.Add(CreateEvent(day1, new TimeOnly(9, 41), "merge", "Merged ACME-4821 retry fix", "github"));
            events.Add(CreateEvent(day1, new TimeOnly(10, 12), "review", "Reviewed design doc v2", "self"));
            events.Add(CreateEvent(day1, new TimeOnly(11, 3), "plan.add", "Ship retry budget for capture path", "self"));
            events.Add(CreateEvent(day1, new TimeOnly(11, 45), "initiative", "Investigated checkout flakiness", "agent"));
            events.Add(CreateEvent(day1, new TimeOnly(12, 30), "note", "Daily stand-up", "self"));

            // Day 2: 3 entries
            var day2 = day1.AddDays(-1);
            events.Add(CreateEvent(day2, new TimeOnly(9, 5), "merge", "Merged ACME-4820 auth fix", "github"));
            events.Add(CreateEvent(day2, new TimeOnly(10, 40), "plan.add", "Review ACME-482913", "self"));
            events.Add(CreateEvent(day2, new TimeOnly(14, 20), "initiative", "Refactored metrics collector", "self"));

            // Day 3: 2 entries
            var day3 = day1.AddDays(-2);
            events.Add(CreateEvent(day3, new TimeOnly(9, 30), "review", "Synced calendar reminders", "self"));
            events.Add(CreateEvent(day3, new TimeOnly(15, 15), "note", "Code review ACME-4819", "self"));

            // Day 4: 4 entries
            var day4 = day1.AddDays(-3);
            events.Add(CreateEvent(day4, new TimeOnly(8, 50), "merge", "Deployed v2.3.1 to staging", "github"));
            events.Add(CreateEvent(day4, new TimeOnly(10, 0), "review", "PR review for ACME-4818", "github"));
            events.Add(CreateEvent(day4, new TimeOnly(13, 20), "initiative", "Performance profiling session", "agent"));
            events.Add(CreateEvent(day4, new TimeOnly(16, 45), "note", "Team sync meeting", "self"));

            // Day 5: 3 entries
            var day5 = day1.AddDays(-4);
            events.Add(CreateEvent(day5, new TimeOnly(9, 15), "merge", "Hotfix for timeout issue", "github"));
            events.Add(CreateEvent(day5, new TimeOnly(11, 30), "plan.add", "Prepare Q4 roadmap", "self"));
            events.Add(CreateEvent(day5, new TimeOnly(14, 50), "review", "Architecture review", "self"));

            // Day 6: 2 entries
            var day6 = day1.AddDays(-5);
            events.Add(CreateEvent(day6, new TimeOnly(10, 20), "initiative", "Database optimization work", "agent"));
            events.Add(CreateEvent(day6, new TimeOnly(15, 40), "note", "1:1 with manager", "self"));

            // Day 7: 1 entry
            var day7 = day1.AddDays(-6);
            events.Add(CreateEvent(day7, new TimeOnly(11, 0), "merge", "Weekly dependency update", "github"));

            return events;
        }

        private static LedgerEvent CreateEvent(DateOnly day, TimeOnly time, string type, string description, string origin)
        {
            return new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = day,
                PrevHash = "0",
                EventHash = "sample-hash",
                OccurredAt = new DateTimeOffset(day.ToDateTime(time), TimeSpan.Zero),
                Origin = origin,
                Kind = "event",
                Type = type,
                PayloadJson = $"{{\"description\":\"{description}\"}}"
            };
        }

        /// <summary>
        /// Generate sample log entries for a specific day.
        /// </summary>
        public static List<LedgerEvent> GenerateSampleEventsForDay(DateOnly day)
        {
            var allEvents = GenerateSampleEvents();
            return allEvents.FindAll(e => e.Day == day);
        }
    }
}