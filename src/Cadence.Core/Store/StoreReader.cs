using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Store reader: reads events and data from the store with various query options.
    /// </summary>
    public class StoreReader
    {
        private readonly Store _store;
        private readonly LedgerProjector _projector;

        public StoreReader(Store store, LedgerProjector projector)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public List<LedgerEvent> ReadEventsForDay(DateOnly day)
        {
            return _projector.GetEventsForDay(day);
        }

        public List<LedgerEvent> ReadEventsForRange(DateOnly start, DateOnly end)
        {
            return _projector.GetAllEvents()
                .Where(e => e.Day >= start && e.Day <= end)
                .OrderBy(e => e.OccurredAt)
                .ToList();
        }

        public List<LedgerEvent> ReadRecentEvents(int count = 10)
        {
            return _projector.GetAllEvents()
                .OrderByDescending(e => e.OccurredAt)
                .Take(count)
                .ToList();
        }

        public List<LedgerEvent> ReadEventsByType(string type)
        {
            return _projector.GetAllEvents()
                .Where(e => e.Type == type)
                .OrderByDescending(e => e.OccurredAt)
                .ToList();
        }

        public List<LedgerEvent> ReadEventsByOrigin(string origin)
        {
            return _projector.GetAllEvents()
                .Where(e => e.Origin.Contains(origin, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(e => e.OccurredAt)
                .ToList();
        }

        public List<LedgerEvent> SearchEvents(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _projector.GetAllEvents();

            return _projector.GetAllEvents()
                .Where(e => 
                    (e.Type != null && e.Type.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                    (e.Origin != null && e.Origin.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                    (e.PayloadJson != null && e.PayloadJson.Contains(query, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(e => e.OccurredAt)
                .ToList();
        }

        public int GetEventCount()
        {
            return _projector.GetAllEvents().Count;
        }

        public int GetEventCountForDay(DateOnly day)
        {
            return _projector.GetEventsForDay(day).Count;
        }

        public Dictionary<string, int> GetEventTypeCounts()
        {
            return _projector.GetAllEvents()
                .GroupBy(e => e.Type)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<DateOnly, int> GetEventCountByDay()
        {
            return _projector.GetAllEvents()
                .GroupBy(e => e.Day)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}