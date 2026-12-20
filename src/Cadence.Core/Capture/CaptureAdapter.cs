using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Capture
{
    /// <summary>
    /// Adapter for capture functionality: listens for capture events and processes them.
    /// </summary>
    public class CaptureAdapter
    {
        private readonly LedgerProjector _projector;
        private bool _isEnabled;

        public CaptureAdapter(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        }

        public bool IsEnabled
        {
            get => _isEnabled;
            set => _isEnabled = value;
        }

        public void Enable()
        {
            _isEnabled = true;
        }

        public void Disable()
        {
            _isEnabled = false;
        }

        public void Capture(string text, string source = "manual")
        {
            if (!_isEnabled || string.IsNullOrWhiteSpace(text))
                return;

            var today = DateOnly.FromDateTime(DateTime.Now);
            var evt = new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = today,
                PrevHash = "0",
                EventHash = "captured",
                OccurredAt = DateTimeOffset.Now,
                Origin = source,
                Kind = "event",
                Type = "note",
                PayloadJson = $"{{\"description\":\"{text}\"}}"
            };

            _projector.AddEvent(evt);
        }

        public List<CapturedItem> GetRecentCaptures(int count = 10)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return _projector.GetEventsForDay(today)
                .Where(e => e.Type == "note")
                .OrderByDescending(e => e.OccurredAt)
                .Take(count)
                .Select(e => new CapturedItem
                {
                    Id = e.Id,
                    Text = ExtractDescription(e),
                    Timestamp = e.OccurredAt,
                    Source = e.Origin
                })
                .ToList();
        }

        private static string ExtractDescription(LedgerEvent e)
        {
            if (e.PayloadJson != null)
            {
                var descMatch = System.Text.RegularExpressions.Regex.Match(e.PayloadJson, "\"description\":\"([^\"]+)\"");
                if (descMatch.Success)
                    return descMatch.Groups[1].Value;
            }
            return "Captured item";
        }
    }

    public class CapturedItem
    {
        public string Id { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTimeOffset Timestamp { get; set; }
        public string Source { get; set; } = string.Empty;
    }
}