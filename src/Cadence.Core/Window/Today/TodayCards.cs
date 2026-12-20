using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Today cards: plan vs done, metrics, found today.
    /// </summary>
    public class TodayCards
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public TodayCards(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public int PlanCount => _projector.GetEventsForDay(_currentDay).Count(e => e.Type == "plan.add");
        public int CompletedCount => _projector.GetEventsForDay(_currentDay).Count(e => e.Type == "task.resolve");
        public int EntryCount => _projector.GetEventsForDay(_currentDay).Count;
        public int CompletionPercent => PlanCount > 0 ? (int)((double)CompletedCount / PlanCount * 100) : 0;

        public string PlanSentence => $"{PlanCount} tasks";
        public string DoneSentence => $"{CompletedCount} of {PlanCount} resolved";
        public string CompletionSentence => $"{CompletionPercent}% of plan complete";

        public List<FoundItem> GetFoundItems()
        {
            var events = _projector.GetEventsForDay(_currentDay);
            
            return events
                .Where(e => e.Type != "plan.add" && e.Type != "task.resolve")
                .OrderByDescending(e => e.OccurredAt)
                .Take(3)
                .Select(e => new FoundItem
                {
                    Title = ExtractTitle(e),
                    Origin = e.Origin,
                    FamilyColor = GetFamilyColor(e)
                })
                .ToList();
        }

        private static string ExtractTitle(LedgerEvent e)
        {
            return e.Type switch
            {
                "merge" => "Merged pull request",
                "review" => "Code review",
                "initiative" => "Initiative update",
                "note" => "Note",
                _ => e.Type.Replace('.', ' ').Replace('_', ' ')
            };
        }

        private static string GetFamilyColor(LedgerEvent e)
        {
            return e.Type switch
            {
                "merge" => "#22C98A",
                "review" => "#5B93FF",
                "initiative" => "#FF8438",
                _ => "#636366"
            };
        }
    }

    public class FoundItem
    {
        public string Title { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string FamilyColor { get; set; } = string.Empty;
    }
}