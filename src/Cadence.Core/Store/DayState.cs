using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Day state: tracks the current state of a day (active, sealed, reopened, etc.)
    /// </summary>
    public class DayState
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public DayState(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set => _currentDay = value;
        }

        public bool IsToday => _currentDay == DateOnly.FromDateTime(DateTime.Now);
        public bool IsSealed => GetEvents().Any(e => e.Type == "day.sealed");
        public bool HasActivity => GetEvents().Any(e => e.Type != "day.sealed");

        public DayStateEnum GetState()
        {
            var events = GetEvents();
            
            if (events.Count == 0)
                return DayStateEnum.Empty;

            if (events.Any(e => e.Type == "day.sealed"))
                return DayStateEnum.Sealed;

            if (events.Any(e => e.Type == "day.reopened"))
                return DayStateEnum.Reopened;

            return DayStateEnum.Active;
        }

        public string GetStateDescription()
        {
            return GetState() switch
            {
                DayStateEnum.Empty => "No activity recorded",
                DayStateEnum.Active => "Day is active",
                DayStateEnum.Sealed => "Day has been sealed",
                DayStateEnum.Reopened => "Day was reopened after sealing",
                _ => "Unknown state"
            };
        }

        public void SealDay()
        {
            if (IsSealed)
                throw new InvalidOperationException("Day is already sealed");

            var evt = new LedgerEvent
            {
                Id = Guid.NewGuid().ToString(),
                Day = _currentDay,
                Type = "day.sealed",
                OccurredAt = DateTimeOffset.UtcNow,
                Origin = "user",
                Kind = "day",
                PrevHash = "0",
                EventHash = CalculateHash(),
                PayloadJson = "{}"
            };

            _projector.AddEvent(evt);
        }

        public void ReopenDay()
        {
            if (!IsSealed)
                throw new InvalidOperationException("Day is not sealed");

            var evt = new LedgerEvent
            {
                Id = Guid.NewGuid().ToString(),
                Day = _currentDay,
                Type = "day.reopened",
                OccurredAt = DateTimeOffset.UtcNow,
                Origin = "user",
                Kind = "day",
                PrevHash = "0",
                EventHash = CalculateHash(),
                PayloadJson = "{}"
            };

            _projector.AddEvent(evt);
        }

        private List<LedgerEvent> GetEvents()
        {
            return _projector.GetEventsForDay(_currentDay);
        }

        private string CalculateHash()
        {
            // Simplified hash calculation
            return Guid.NewGuid().ToString("N").Substring(0, 16);
        }
    }

    public enum DayStateEnum
    {
        Empty,
        Active,
        Sealed,
        Reopened
    }
}