using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Day history line: tracks the sequence of days and their events for timeline views.
    /// </summary>
    public class DayHistoryLine
    {
        private readonly LedgerProjector _projector;

        public DayHistoryLine(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public List<DayHistoryEntry> GetHistory(DateOnly startDate, DateOnly endDate)
        {
            var entries = new List<DayHistoryEntry>();
            var currentDay = startDate;

            while (currentDay <= endDate)
            {
                var events = _projector.GetEventsForDay(currentDay);
                entries.Add(new DayHistoryEntry
                {
                    Day = currentDay,
                    EventCount = events.Count,
                    IsSealed = events.Any(e => e.Type == "day.sealed"),
                    HasActivity = events.Any(e => e.Type != "day.sealed")
                });
                currentDay = currentDay.AddDays(1);
            }

            return entries;
        }

        public List<DayHistoryEntry> GetRecentHistory(int days = 30)
        {
            var endDate = DateOnly.FromDateTime(DateTime.Now);
            var startDate = endDate.AddDays(-(days - 1));
            return GetHistory(startDate, endDate);
        }

        public int GetStreak()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var streak = 0;
            var currentDay = today;

            while (true)
            {
                var events = _projector.GetEventsForDay(currentDay);
                if (events.Count == 0)
                    break;

                streak++;
                currentDay = currentDay.AddDays(-1);
            }

            return streak;
        }

        public DateOnly? GetFirstActivityDate()
        {
            var allEvents = _projector.GetAllEvents();
            if (allEvents.Count == 0)
                return null;

            return allEvents.Min(e => e.Day);
        }

        public DateOnly? GetLastActivityDate()
        {
            var allEvents = _projector.GetAllEvents();
            if (allEvents.Count == 0)
                return null;

            return allEvents.Max(e => e.Day);
        }
    }

    public class DayHistoryEntry
    {
        public DateOnly Day { get; set; }
        public int EventCount { get; set; }
        public bool IsSealed { get; set; }
        public bool HasActivity { get; set; }
    }
}