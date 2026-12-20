using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Log
{
    /// <summary>
    /// Reads and formats journal entries for display.
    /// </summary>
    public class JournalReading
    {
        private readonly LedgerProjector _projector;

        public JournalReading(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        /// <summary>
        /// Get journal entries for a specific day.
        /// </summary>
        public List<JournalEntry> GetEntriesForDay(DateOnly day)
        {
            var events = _projector.GetEventsForDay(day);
            
            return events
                .Where(e => e.Type == "note" || e.Type == "journal")
                .OrderBy(e => e.OccurredAt)
                .Select(e => new JournalEntry
                {
                    Time = e.OccurredAt.ToString("HH:mm"),
                    Content = ExtractContent(e),
                    Type = e.Type
                })
                .ToList();
        }

        /// <summary>
        /// Get journal entries for a date range.
        /// </summary>
        public List<JournalEntry> GetEntriesForRange(DateOnly start, DateOnly end)
        {
            var events = _projector.GetEventsInRange(start, end);
            
            return events
                .Where(e => e.Type == "note" || e.Type == "journal")
                .OrderBy(e => e.OccurredAt)
                .Select(e => new JournalEntry
                {
                    Time = e.OccurredAt.ToString("HH:mm"),
                    Content = ExtractContent(e),
                    Type = e.Type,
                    Day = e.Day
                })
                .ToList();
        }

        /// <summary>
        /// Search journal entries by text.
        /// </summary>
        public List<JournalEntry> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<JournalEntry>();

            var allEvents = _projector.GetAllEvents();
            var search = query.ToLowerInvariant();

            return allEvents
                .Where(e => e.Type == "note" || e.Type == "journal")
                .Where(e => ExtractContent(e).ToLowerInvariant().Contains(search))
                .OrderByDescending(e => e.OccurredAt)
                .Select(e => new JournalEntry
                {
                    Time = e.OccurredAt.ToString("HH:mm"),
                    Content = ExtractContent(e),
                    Type = e.Type,
                    Day = e.Day
                })
                .ToList();
        }

        /// <summary>
        /// Get journal statistics.
        /// </summary>
        public JournalStats GetStats()
        {
            var allEvents = _projector.GetAllEvents();
            var journalEvents = allEvents.Where(e => e.Type == "note" || e.Type == "journal").ToList();

            return new JournalStats
            {
                TotalEntries = journalEvents.Count,
                UniqueDays = journalEvents.Select(e => e.Day).Distinct().Count(),
                AveragePerDay = journalEvents.Count > 0 
                    ? (double)journalEvents.Count / journalEvents.Select(e => e.Day).Distinct().Count() 
                    : 0
            };
        }

        private static string ExtractContent(LedgerEvent e)
        {
            // Extract content from payload JSON
            // Simplified: would parse payload in full implementation
            if (e.PayloadJson != null)
            {
                // Try to extract description field
                var descMatch = System.Text.RegularExpressions.Regex.Match(e.PayloadJson, "\"description\":\"([^\"]+)\"");
                if (descMatch.Success)
                    return descMatch.Groups[1].Value;
            }

            return e.Type switch
            {
                "note" => "Note",
                "journal" => "Journal entry",
                _ => "Entry"
            };
        }
    }

    public class JournalEntry
    {
        public string Time { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateOnly? Day { get; set; }
    }

    public class JournalStats
    {
        public int TotalEntries { get; set; }
        public int UniqueDays { get; set; }
        public double AveragePerDay { get; set; }
    }
}