using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Today input: log something field and quick entry.
    /// </summary>
    public class TodayInput
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public TodayInput(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public string PlaceholderText => "Merged ACME-4821 retry fix";
        public string HintText => "From anywhere: press Ctrl+Shift+C.";

        public void AddEntry(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            var evt = new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = _currentDay,
                PrevHash = "0",
                EventHash = "entry",
                OccurredAt = DateTimeOffset.Now,
                Origin = "self",
                Kind = "event",
                Type = "note",
                PayloadJson = $"{{\"description\":\"{text}\"}}"
            };

            _projector.AddEvent(evt);
        }

        public List<string> GetRecentEntries(int count = 5)
        {
            return _projector.GetEventsForDay(_currentDay)
                .Where(e => e.Type == "note")
                .OrderByDescending(e => e.OccurredAt)
                .Take(count)
                .Select(e => ExtractDescription(e))
                .ToList();
        }

        private static string ExtractDescription(LedgerEvent e)
        {
            // Extract description from payload JSON
            if (e.PayloadJson != null)
            {
                var descMatch = System.Text.RegularExpressions.Regex.Match(e.PayloadJson, "\"description\":\"([^\"]+)\"");
                if (descMatch.Success)
                    return descMatch.Groups[1].Value;
            }

            return "Note";
        }
    }
}