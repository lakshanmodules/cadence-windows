using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Window.Today
{
    /// <summary>
    /// Today band model: coordinates the top band of the Today view.
    /// </summary>
    public class TodayBandModel
    {
        private readonly LedgerProjector _projector;
        private DateOnly _currentDay;

        public TodayBandModel(LedgerProjector projector)
        {
            _projector = projector ?? throw new ArgumentNullException(nameof(projector));
            _currentDay = DateOnly.FromDateTime(DateTime.Now);
        }

        public DateOnly CurrentDay
        {
            get => _currentDay;
            set { _currentDay = value; }
        }

        public string DayKicker => $"{_currentDay.DayOfWeek} {_currentDay.Day} {_currentDay.Month}";
        public string DaySentence => $"You have logged {_projector.GetEventsForDay(_currentDay).Count} items";

        public bool IsToday => _currentDay == DateOnly.FromDateTime(DateTime.Now);
        public bool IsSealed => _projector.GetEventsForDay(_currentDay).Any(e => e.Type == "day.sealed");

        public string GetHeadline()
        {
            var events = _projector.GetEventsForDay(_currentDay);
            if (events.Count == 0)
                return "No activity yet today.";

            var sealed_ = events.Any(e => e.Type == "day.sealed");
            if (sealed_)
                return "Day sealed. Well done.";

            return "Right in your rhythm.";
        }
    }
}