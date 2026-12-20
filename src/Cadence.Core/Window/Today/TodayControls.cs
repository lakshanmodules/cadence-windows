using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Today controls: action buttons and quick actions.
    /// </summary>
    public class TodayControls
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public TodayControls(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public bool CanSealDay => !_projector.GetEventsForDay(_currentDay).Any(e => e.Type == "day.sealed");
        public bool CanReopenDay => _projector.GetEventsForDay(_currentDay).Any(e => e.Type == "day.sealed");

        public void SealDay()
        {
            // Add day.sealed event
            var evt = new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = _currentDay,
                PrevHash = "0",
                EventHash = "sealed",
                OccurredAt = DateTimeOffset.Now,
                Origin = "self",
                Kind = "event",
                Type = "day.sealed",
                PayloadJson = "{}"
            };

            _projector.AddEvent(evt);
        }

        public void ReopenDay()
        {
            // Remove day.sealed event (in production, this would be more complex)
            // For now, just mark as not sealed
        }

        public void PlanDay()
        {
            // Navigate to plan view
        }

        public void WrapUp()
        {
            // Navigate to wrap up view
        }

        public void NotWorkingToday()
        {
            // Mark today as day off
            var evt = new LedgerEvent
            {
                Id = Ulid.NewGuid(),
                Day = _currentDay,
                PrevHash = "0",
                EventHash = "day-off",
                OccurredAt = DateTimeOffset.Now,
                Origin = "self",
                Kind = "event",
                Type = "day.off",
                PayloadJson = "{}"
            };

            _projector.AddEvent(evt);
        }
    }
}