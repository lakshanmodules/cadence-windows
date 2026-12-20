using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Store
{
    /// <summary>
    /// Day clock: tracks the current day, provides day boundaries, and manages day state.
    /// </summary>
    public class DayClock
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public DayClock(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public DateTime DayStart => _currentDay.ToDateTime(new TimeOnly(0, 0));
        public DateTime DayEnd => _currentDay.ToDateTime(new TimeOnly(23, 59, 59));

        public bool IsToday => _currentDay == DateOnly.FromDateTime(DateTime.Now);
        public bool IsSealed => _projector.GetEventsForDay(_currentDay).Any(e => e.Type == "day.sealed");

        public TimeSpan TimeInDay
        {
            get
            {
                if (!IsToday)
                    return TimeSpan.Zero;
                
                var now = DateTime.Now;
                var start = DayStart;
                return now - start;
            }
        }

        public string DayKicker => $"{_currentDay.DayOfWeek} {_currentDay.Day} {_currentDay.Month}";
        public string DaySentence => $"You have logged {_projector.GetEventsForDay(_currentDay).Count} items";

        public void AdvanceDay()
        {
            _currentDay = _currentDay.AddDays(1);
        }

        public void RewindDay()
        {
            _currentDay = _currentDay.AddDays(-1);
        }

        public void SetToToday()
        {
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public void SetToDay(DateOnly day)
        {
            _currentDay = day;
        }
    }
}